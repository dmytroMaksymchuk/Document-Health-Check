using com.sun.tools.javac.util;
using com.sun.xml.@internal.fastinfoset.vocab;
using DocumentFormat.OpenXml.ExtendedProperties;
using java.lang;
using javax.management.loading;
using Newtonsoft.Json;
using opennlp.tools.tokenize;
using Python.Runtime;
using sun.security.krb5.@internal.tools;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Text.RegularExpressions;
using TorchSharp;
using TorchSharp.Modules;
using webapi.Data.DTO;
using webapi.DocumentModule.Abstract.TorchSharp;
using static TorchSharp.torch;
using static TorchSharp.torch.nn;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using DocumentFormat.OpenXml.Math;

namespace webapi.DocumentModule.Implementations.ConsistencyModule
{
    public class ConsistencyModule : AbstractTorchSharpModule
    {
        private static int win_size = 4;
        private static int embed_dim = 300;
        private static int max_seq_length = 256;

        private static Dictionary<string, int> vocab;
        private Pyscript script;
        private Tensor batchX;
        private Tensor batchY;
       
        public override string Name { get; } = "Consistency";

        public override string ModelPath { get; } = "./Data/PyTorch/Consistency.model.bin";

        public ConsistencyModule() : base() {
            vocab = new Dictionary<string, int>();
            script = new Pyscript();
        }

        public override ModuleResponse Evaluate(DocumentParser parser)
        {
            var paragraphs = parser.JustText().Where(p => !p.Key.StartsWith("heading")).Select(p => p.Value);
            string path = "./DocumentModule/Implementations/ConsistencyModule/PythonModel/evaluate.py";
            double score = 0.0;

            for (int i = 0; i < paragraphs.Count(); i++)
            {
                for (int j = i + 1; j < paragraphs.Count(); j++)
                {
                    var par1 = paragraphs.ElementAt(i);
                    var par2 = paragraphs.ElementAt(j);

                    //script.InvokePythonPreprocessing(path + "string_to_vec" + par1 + JsonConvert.SerializeObject(embeddings) + JsonConvert.SerializeObject(vocab));
                    var output = script.PythonOutput;
                    var a = JObject.Parse(output).ToObject<Array>();

                    //script.InvokePythonPreprocessing(path + "string_to_vec" + par2 + JsonConvert.SerializeObject(embeddings) + JsonConvert.SerializeObject(vocab));
                    output = script.PythonOutput;
                    var b = JObject.Parse(output).ToObject<Array>();

                    script.InvokePythonPreprocessing(path + "cosine_similarity" + JsonConvert.SerializeObject(a) + JsonConvert.SerializeObject(b));
                    output = script.PythonOutput;
                    score += JObject.Parse(output).ToObject<double>();
                }
            }

            return new ModuleResponse("consistency", new decimal(score));
        }

        public override Module<Tensor, Tensor> GetModel()
        {
            return Linear(1, 1);
        }

        private void runTrainScript()
        {
            script.InvokePythonPreprocessing("./DocumentModule/Implementations/ConsistencyModule/main.py");
            var output = script.PythonOutput;

            dynamic result = JsonConvert.DeserializeObject(output);
            JObject o = JObject.Parse(output);
            vocab = JObject.Parse((string)o["vocab"]).ToObject<Dictionary<string, int>>();
        }

        public override void Train()
        {

            runTrainScript();
            //_model = new ConsistencyModel(vocab.Count, embed_dim);

        }
    }

    public class ConsistencyModel : Module<Tensor, Tensor>
    {
        //bag of words model
        private Embedding embeddings;
        private Module<Tensor, Tensor> linear;

        public ConsistencyModel(long vocab_size, long embed_dim) : base(nameof(ConsistencyModel))
        {
            embeddings = Embedding(vocab_size, embed_dim, 1);
            var initrange = 0.5;
            init.uniform_(embeddings.weight, -initrange, initrange);

            linear = Linear(embed_dim, vocab_size);

            RegisterComponents();

        }


        //input: word IDs (indices of word in vocabulary) ; output: N-dimensional vector, n = vocab_size
        public override Tensor forward(Tensor input)
        {
            using Tensor x = embeddings.forward(input);
            x.mean(new long[] { 1 });
            return linear.forward(x);
        }

    }

}
