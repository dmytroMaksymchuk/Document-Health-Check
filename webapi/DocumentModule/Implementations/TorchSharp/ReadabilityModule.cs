using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using System.Text.RegularExpressions;
using TorchSharp;
using webapi.Data;
using webapi.Data.Entities;
using webapi.DocumentModule.Abstract.TorchSharp;
using webapi.FeatureExtractors;
using static TorchSharp.torch;

namespace webapi.DocumentModule.Implementations.TorchSharp
{
    public class ReadabilityModule : AbstractTorchSharpModule
    {
        public override string Name { get; } = "Readability";

        public override string ModelPath { get; } = "./Data/PyTorch/Readability.model.bin";

        public ReadabilityModule() : base() { }

        public override ModuleResponse Evaluate(DocumentParser parser)
        {
            float readability = 0.0f;
            for (int i = 0; i < 5; i++)
            {
                string par = parser.getListOfParagraphs().ElementAt(i);
                Console.WriteLine(par);
                Tensor input = Text2Tensor(par);

                Tensor output = _model.forward(input);
                readability += output.ToScalar().ToSingle();
            }

            return new ModuleResponse("readability", new decimal(readability));
        }

        public override nn.Module<Tensor, Tensor> GetModel()
        {
            return new ReadabilityModel();
        }

        public override void Train()
        { 
            var config = new CsvConfiguration(CultureInfo.InvariantCulture) { Delimiter = ";", MissingFieldFound = null };
            Func<Tensor, Tensor> normGradeLevel = (x) => (x - 100.0f) / (1900.0f - 100.0f);
            Func<Tensor, Tensor> toGradeLevel = (x) => x * (1900.0f - 100.0f) + 100.0f;

            int N = 100;
            IEnumerable<CearModel> records;
            using (var streamReader = new StreamReader("./Data/cear.csv"))
            {
                using (var csvReader = new CsvReader(streamReader, config))
                {
                    records = csvReader.GetRecords<CearModel>().ToList().Take(N);
                }
            }

            int index = 0;
            Tensor x = torch.cat(records.Select(row =>
            {
                Console.WriteLine(index ++);
                return Text2Tensor(row.Excerpt);
            }).ToList()).reshape(N, 4);
            Tensor Y = tensor(
                records.Select(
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
                    .ToArray()).reshape(N, 1);

            //var x = X - X.min(0).values;
            //x = x / x.max(0).values;
            //var x = X;
           
            var y = normGradeLevel(Y);
            
            var learning_rate = 0.01f;
            _model = new ReadabilityModel();
            PrintWeights();

            var loss = nn.MSELoss();

            var optimizer = torch.optim.Adam(_model.parameters(), learning_rate);
            var lr_scheduler = torch.optim.lr_scheduler.StepLR(optimizer, 10, 0.9);
            for (int i = 0; i < 100; i++)
            {
                // Clear the gradients before doing the back-propagation
                _model.zero_grad();
                // Compute the loss
                using var output = loss.forward(_model.forward(x), y);
                
                //output.print();

                //PrintWeights();
                // Do back-progatation, which computes all the gradients.
                output.backward();


                optimizer.step();
                lr_scheduler.step();
                //PrintWeights();
            }


            //toGradeLevel(_model.forward(x)).print();
            //toGradeLevel(y).print();
            PrintWeights();
            _model.forward(x).print();
            y.print();
            var final_loss = loss.forward(_model.forward(x), y).item<float>();
            Console.WriteLine("----------------");
            Console.WriteLine(final_loss);

            this.Save();
            
        }

        private Tensor Text2Tensor(string str)
        {
            return tensor(new float[] {
                    FeatureExtractorService.FleschKincaid(str),
                    FeatureExtractorService.GunningFog(str),
                    FeatureExtractorService.Modvar(str),
                    FeatureExtractorService.Ver(str),
                    //FeatureExtractorService.AoA_words(str),
                    //FeatureExtractorService.Familiarity(str)
                }, requires_grad: true
            );
        }

        public class ReadabilityModel : nn.Module<Tensor, Tensor>
        {
            private nn.Module<Tensor, Tensor> lin1 = nn.Linear(4, 1);

            public ReadabilityModel() : base(nameof(ReadabilityModel))
            {
                RegisterComponents();
            }

            public override Tensor forward(Tensor input)
            {
                
                //using var norm = nn.functional.batch_norm(input, torch.zeros(4), torch.ones(4
                return nn.functional.Sigmoid(lin1.forward(input));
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
