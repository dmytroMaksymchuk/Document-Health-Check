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
using webapi.Services;
using static opennlp.tools.formats.ad.ADSentenceStream;
using static TorchSharp.torch;
using static TorchSharp.torch.nn;
using static webapi.DocumentModule.Implementations.TorchSharp.ReadabilityModule;
using Newtonsoft.Json;

namespace webapi.DocumentModule.Implementations.TorchSharp
{
    public class ConsistencyModule : AbstractTorchSharpModule
    {
        private static int win_size = 4;
        private static int embed_dim = 300;
        private static int max_seq_length = 256;
        private static Dictionary<string, int> vocab = new Dictionary<string, int>();
        private Tensor batchX;
        private Tensor batchY;
        private string pythonOutput = ""; // Variable to store the output from the Python script

        public override string Name { get; } = "Consistency";

        public override string ModelPath { get; } = "./Data/PyTorch/Consistency.model.bin";

        public ConsistencyModule() : base() { }

        private void InvokePythonPreprocessing()
        {
            string pythonPath = "python";                         
            string scriptPath = "C:\\Users\\abat\\PycharmProjects\\ConsistencyModule\\main.py";                                

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = pythonPath,
                Arguments = scriptPath,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (System.Diagnostics.Process process = new System.Diagnostics.Process())
            {
                process.StartInfo = startInfo;
                process.OutputDataReceived += (sender, e) => HandlePythonOutput(e.Data);
                process.ErrorDataReceived += (sender, e) => HandlePythonError(e.Data);

                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                process.WaitForExit();
            }

        }

        private void HandlePythonOutput(string output)
        {
            if (!string.IsNullOrEmpty(output))
            {
                pythonOutput += output;
            }
        }

        private void HandlePythonError(string error)
        {
            // Handle any errors from the Python script if needed
        }

        private void UsePythonOutput()
        {
            dynamic result = JsonConvert.DeserializeObject(pythonOutput);
            vocab = result.Item1.ToObject<Dictionary<string, int>>();
            batchX = result.Item2.ToObject<Tensor>();
            batchY = result.Item3.ToObject<Tensor>();

        }


        public override ModuleResponse Evaluate(DocumentParser parser)
        {
            return null;
        }

        public override nn.Module<Tensor, Tensor> GetModel()
        {
            return nn.Linear(1,1);
        }

        public override void Train()
        {
            InvokePythonPreprocessing();
            UsePythonOutput();
            Console.WriteLine(vocab);
            //_model = new ConsistencyModel(vocab.Count, embed_dim);

        }
    }

    public class ConsistencyModel : nn.Module<Tensor, Tensor>
    {
        //bag of words model
        private Embedding embeddings;
        private nn.Module<Tensor, Tensor> linear; 

        public ConsistencyModel(long vocab_size, long embed_dim) : base(nameof(ConsistencyModel))
        {
            embeddings = nn.Embedding(vocab_size, embed_dim, 1);
            var initrange = 0.5;
            init.uniform_(embeddings.weight, -initrange, initrange);

            linear = nn.Linear(embed_dim, vocab_size);

            RegisterComponents();

        }

        //input: word IDs (indices of word in vocabulary) ; output: N-dimensional vector, n = vocab_size
        public override Tensor forward(Tensor input)
        {
            using Tensor x = embeddings.forward(input);
            x.mean(new long[] {1});
            return linear.forward(x);
        }

    }
    
}
