using CsvHelper;
using CsvHelper.Configuration;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using TorchSharp;
using webapi.Data.Entities;
using webapi.DocumentModule.Abstract.TorchSharp;
using webapi.FeatureExtractors;
using static TorchSharp.torch;
using webapi.Data.DTO;

namespace webapi.DocumentModule.Implementations.TorchSharp
{
    public class ReadabilityModule : AbstractTorchSharpModule
    {
        public override string Name { get; } = "Readability";

        public override string ModelPath { get; } = "./Data/PyTorch/Readability.model.bin";

        private static readonly float _correctReadability = 6.5f; 

        public ReadabilityModule() : base() { }

        public override ModuleResponse Evaluate(DocumentParser parser)
        {
            float readability = 0.0f;
            int total_length = 0;
            var paragraphs = parser.JustText().Where(p => !p.Key.StartsWith("heading")).Select(p => p.Value);
            foreach (var par in paragraphs)
            {
                Console.WriteLine(par);
                Console.WriteLine("----------------");
                Tensor input = Text2Tensor(par);

                Tensor output = _model.forward(input).argmax() + 1;
                readability += output.ToScalar().ToSingle() * par.Count();
                total_length += par.Count();
            }

            double offset = Math.Abs((readability / total_length) - _correctReadability) * 10.0;
            double score = 100.0 - Math.Pow(offset, 1.35);
            if (score < 0)
            {
                score = 0;
            }

            //weighted readability w.r.t. paragraph lengths
            return new ModuleResponse("readability", new decimal(score)); 
        }

        public override nn.Module<Tensor, Tensor> GetModel()
        {
            return new ReadabilityModel();
        }

        public override void Train()
        { 
            var config = new CsvConfiguration(CultureInfo.InvariantCulture) { Delimiter = ";", MissingFieldFound = null };

            int N = 4000;
            IEnumerable<CearModel> records;
            using (var streamReader = new StreamReader("./Data/cear.csv"))
            {
                using (var csvReader = new CsvReader(streamReader, config))
                {
                    records = csvReader.GetRecords<CearModel>().ToList().Take(N);
                }
            }

            int index = 0;
            Tensor[] X = records.Select(row =>
            {
                Console.WriteLine(index++);
                return Text2Tensor(row.Excerpt);
            }).ToArray();
            Tensor[] Y = records
                .Select(
                    row =>
                    {
                        if (float.TryParse(row.LexileBand, out float number))
                        {
                            return number;
                        }
                        else
                        {
                            float avg = 0;
                            var matches = Regex.Matches(row.LexileBand, @"\d+");
                            ;
                            foreach (string match in matches)
                            {
                                avg += float.Parse(match);
                            }

                            return avg /= 2.0f;
                        }
                    })
                .Select(label =>
                {
                    int index = (int)(((label / 100) - 1) / 2);
                    var arr = new float[10];
                    arr[index] = 1.0f;
                    return tensor(arr);
                })
                .ToArray();
           
            var learning_rate = 0.0015f;
            _model = new ReadabilityModel();
            var loss = nn.CrossEntropyLoss();
            var optimizer = torch.optim.Adam(_model.parameters(), learning_rate);

            int train_size = (int)(0.8f * N);
            var indices = Enumerable.Range(0, N).ToList();

            

            var train_indices = indices.Take(train_size);
            var test_indices = indices.Skip(train_size);

            var x_train = torch.vstack(train_indices.Select(i => X[i]).ToList());
            var y_train = torch.vstack(train_indices.Select(i => Y[i]).ToList());
            var x_test = torch.vstack(test_indices.Select(i => X[i]).ToList());
            var y_test = torch.vstack(test_indices.Select(i => Y[i]).ToList());

            for (int i = 0; i < 2000; i++)
            {
                using var output = loss.forward(_model.forward(x_train), y_train);
                output.backward();
                optimizer.step();
                optimizer.zero_grad();
            }

            float acc = 0;
            foreach(int idx in indices)
            {
                var predicted_class = _model.forward(X[idx]).argmax().item<Int64>();
                var true_class = Y[idx].argmax().item<Int64>();
                Console.WriteLine(predicted_class + " vs " + true_class);
                acc += (predicted_class == true_class) ? 1 : 0;
            }

            Console.WriteLine("----------------");
            Console.WriteLine("Accuracy overall: " + (acc / indices.Count()));

            this.Save();
            
        }

        private Tensor Text2Tensor(string str)
        {
           
            return tensor(new float[] {
                    FeatureExtractorService.FleschKincaid(str),
                    FeatureExtractorService.GunningFog(str),
                    FeatureExtractorService.Modvar(str),
                    FeatureExtractorService.Ver(str),
                    FeatureExtractorService.AoA_words(str),
                    FeatureExtractorService.Familiarity(str)
                }, requires_grad: true
            );
        }


        public class ReadabilityModel : nn.Module<Tensor, Tensor>
        {
            private nn.Module<Tensor, Tensor> lin1 = nn.Linear(6, 10);

            public ReadabilityModel() : base(nameof(ReadabilityModel))
            {
                RegisterComponents();
            }

            public override Tensor forward(Tensor input)
            {
                return lin1.forward(input);
            }

        }

        public void PrintWeights()
        {
            Console.WriteLine("------------------\n Module Weights");
            foreach (var p in this._model.parameters())
            {
                p.print();
            }
            Console.WriteLine("------------------");
        }
    }


}
