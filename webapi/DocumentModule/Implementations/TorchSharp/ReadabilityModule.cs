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
                

            var learning_rate = 0.01f;
            var loss = nn.MSELoss();
            var optimizer = torch.optim.SGD(_model.parameters(), learning_rate);
            const int epochs = 1;

            for (int i = 0; i < epochs; i++)
            {
                // Compute the loss
                using var output = loss.forward(_model.forward(X), Y);

                // Clear the gradients before doing the back-propagation
                _model.zero_grad();

                // Do back-propagation, which computes all the gradients.
                output.backward();

                optimizer.step();
            }

            float acc = loss.forward(_model.forward(X), Y).item<float>();
            Console.WriteLine(acc);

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
                });
        }

        public class ReadabilityModel : nn.Module<Tensor, Tensor>
        {
            private nn.Module<Tensor, Tensor> lin1 = nn.Linear(6, 10);
            private nn.Module<Tensor, Tensor> lin2 = nn.Linear(10, 10);
            private nn.Module<Tensor, Tensor> lin3 = nn.Linear(10, 1);

            public ReadabilityModel() : base(nameof(ReadabilityModel))
            {
                RegisterComponents();
            }

            public override Tensor forward(Tensor input)
            {
                input.print();
                var output1 = nn.functional.relu(lin1.forward(input));
                output1.print();
                var output2 =lin2.forward(output1);
                output2.print();
                var output3 = lin3.forward(output2);
                return output3;
            }
        }
    }


}
