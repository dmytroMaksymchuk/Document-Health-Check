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
            Tensor X = torch.cat(records.Select(row =>
            {
                Console.WriteLine(index ++);
                return Text2Tensor(row.Excerpt);
            }).ToList()).reshape(N, 6);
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
                    }).ToArray()).reshape(N, 1);


            var mean = Y.mean();
            var std = Y.std();
            Y = (Y - mean) / std;

            _model = new ReadabilityModel();
            var loss = nn.MSELoss();
            loss.forward(_model.forward(X), Y).item<float>();
            var learning_rate = 0.01f;

            var optimizer = torch.optim.SGD(_model.parameters(), learning_rate);

            for (int i = 0; i < 1; i++)
            {
                // Compute the loss
                using var output = loss.forward(_model.forward(X), Y);

                // Clear the gradients before doing the back-propagation
                _model.zero_grad();

                // Do back-progatation, which computes all the gradients.
                output.backward();

                optimizer.step();
            }

            ((_model.forward(X) * std) + mean).print();
            ((Y * std) + mean).print();
            loss.forward(_model.forward(X), Y).item<float>();

            this.Save();
            
        }

        private Tensor Text2Tensor(string str)
        {
            return tensor(new float[] {
                    1.0f,//FeatureExtractorService.FleschKincaid(str),
                    1.0f,//FeatureExtractorService.GunningFog(str),
                    1.0f,//FeatureExtractorService.Modvar(str),
                    1.0f,//FeatureExtractorService.Ver(str),
                    1.0f,//FeatureExtractorService.AoA_words(str),
                    1.0f//FeatureExtractorService.Familiarity(str)
                } ,
                requires_grad: true
            );
        }

        public class ReadabilityModel : nn.Module<Tensor, Tensor>
        {
            private nn.Module<Tensor, Tensor> lin1 = nn.Linear(6, 10);
            private nn.Module<Tensor, Tensor> lin2 = nn.Linear(10, 1);

            public ReadabilityModel() : base(nameof(ReadabilityModel))
            {
                RegisterComponents();
            }

            public override Tensor forward(Tensor input)
            {
                using var x = lin1.forward(input);
                return lin2.forward(x);
            }
        }
    }


}
