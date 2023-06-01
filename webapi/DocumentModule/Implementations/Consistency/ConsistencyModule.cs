using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TorchSharp.Modules;
using webapi.Data.DTO;
using webapi.DocumentModule.Abstract.TorchSharp;
using webapi.Services;
using static TorchSharp.torch;
using static TorchSharp.torch.nn;

namespace webapi.DocumentModule.Implementations.ConsistencyModule
{
    public class ConsistencyModule : AbstractTorchSharpModule
    {
        private static int win_size = 4;
        private static int embed_dim = 300;
        private static int max_seq_length = 256;

        private Dictionary<string, int> vocab;
        private PythonScriptService scriptService;
        private Tensor batchX;
        private Tensor batchY;
       
        public override string Name { get; } = "Consistency";

        public override string ModelPath { get; } = "./Data/PyTorch/Consistency.model.bin";

        public ConsistencyModule() : base() {
            this.vocab = new Dictionary<string, int>();
            this.scriptService = new PythonScriptService();
        }

        public override ModuleResponse Evaluate(DocumentParser parser)
        {
            var paragraphs = parser.GetParagraphs();
            string path = "./DocumentModule/Implementations/ConsistencyModule/PythonModel/evaluate.py";
            double score = 0.0;
            string embeddings = "";

            for (int i = 0; i < paragraphs.Count(); i++)
            {
                for (int j = i + 1; j < paragraphs.Count(); j++)
                {
                    var par1 = paragraphs.ElementAt(i);
                    var par2 = paragraphs.ElementAt(j);

                    scriptService.InvokePythonScript(path + "string_to_vec" + par1 + JsonConvert.SerializeObject(embeddings) + JsonConvert.SerializeObject(vocab));
                    var a = scriptService.GetFromOutput<Array>();

                    scriptService.InvokePythonScript(path + "string_to_vec" + par2 + JsonConvert.SerializeObject(embeddings) + JsonConvert.SerializeObject(vocab));
                    var b = scriptService.GetFromOutput<Array>();

                    scriptService.InvokePythonScript(path + "cosine_similarity" + JsonConvert.SerializeObject(a) + JsonConvert.SerializeObject(b));
                    score += scriptService.GetFromOutput<double>();
                }
            }

            return new ModuleResponse("consistency", new decimal(score));
        }

        public override Module<Tensor, Tensor> GetModel()
        {
            return Linear(1, 1);
        }

        public override void Train()
        {
            scriptService.InvokePythonScript("./DocumentModule/Implementations/Consistency/main.py");

            vocab = scriptService.GetFromOutput<Dictionary<string, int>>();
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
