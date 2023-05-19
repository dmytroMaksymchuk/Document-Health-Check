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
                    }).ToArray()).reshape(N, 1);

            var x = X - X.min(0).values;
            x = x / x.max(0).values;

            var b = Y.min();
            var a = (Y - b).max();
            Y = (Y - b) / a;
            
            var learning_rate = 0.001f;
            _model = new ReadabilityModel();

            var loss = nn.MSELoss();

            for (int i = 0; i < 10; i++)
            {
                var output = loss.forward(_model.forward(x), Y);
                // Clear the gradients before doing the back-propagation
                _model.zero_grad();

                // Do back-progatation, which computes all the gradients.
                output.backward();

                // Adjust the weights using the gradients.
                using (torch.no_grad())
                {
                    foreach (var param in _model.parameters())
                    {
                        var grad = param.grad();
                        if (grad is not null)
                        {
                            var update = grad.mul(learning_rate);
                            param.sub_(update);
                        }
                    }
                }
            }

            (_model.forward(x) * a + b).print();
            (Y * a + b).print();
            var final_loss = loss.forward(_model.forward(x), Y).item<float>();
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
                }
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
                
                //using var norm = nn.functional.batch_norm(input, torch.zeros(4), torch.ones(4));
                return nn.functional.Sigmoid(lin1.forward(input));
            }
        }
    }


}
