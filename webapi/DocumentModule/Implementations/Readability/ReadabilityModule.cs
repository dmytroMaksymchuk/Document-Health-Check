using System.Globalization;
using System.Text.RegularExpressions;
using CsvHelper.Configuration;
using TorchSharp;
using webapi.Attributes;
using webapi.Data.DTO;
using webapi.Data.Entities;
using webapi.DocumentModule.AbstractModules.TorchSharp;
using webapi.DocumentParsers;
using webapi.FeatureExtractor;
using webapi.Services;
using static TorchSharp.torch;

namespace webapi.DocumentModule.Implementations.Readability;

/// <summary>
/// Module for assessing the readability of a given document.
/// This is done by feeding all the text of the document to a machine learning
/// model that classifies the text to a certain difficulty level for the reader.
/// The farther the difficulty level is off from the recommended level, the
/// lower the final score gets 
/// </summary>
[DocumentModule]
public class ReadabilityModule : AbstractTorchSharpModule
{
  
    /// <inheritdoc />
    public override string Name { get; } = "Readability";

    /// <inheritdoc />
    public override List<string> AcceptedDocumentTypes { get; } = new() {"ALL"};

    /// <summary>
    /// Path to the machine learning model for assessing readability
    /// </summary>
    public override string ModelPath { get; set; } = "./Data/PyTorch/Readability.model.bin";

    /// <summary>
    /// Reader for CSV files
    /// </summary>
    private readonly CSVreader _CSVreader;

    /// <summary>
    /// Recommended Readability difficulty level
    /// </summary>
    private const float CorrectReadability = 6.5f;

    /// <summary>
    /// Path to the dataset on which the machine learning model is trained
    /// </summary>
    public string TrainingData { get; set; }= "./Data/cear.csv";

    /// <summary>
    /// The featureExtractionService for extracting features out of text
    /// </summary>
    private readonly FeatureExtractorService _featureExtractor;

    /// <summary>
    /// constructor for the readability module
    /// </summary>
    /// <param name="featureExtractor">The featureExtractionService that helps with extracting useful metrics out of text</param>
    /// <param name="csvReader">A CSV reader for reading statistics about words outCSV files</param>
    /// <param name="modelLoader">Loader for loading the machine learning model</param>
    public ReadabilityModule(FeatureExtractorService featureExtractor, CSVreader csvReader, ModelLoader modelLoader) : base(modelLoader)
    {
        _featureExtractor = featureExtractor;
        _CSVreader = csvReader;
    }
    
    /// <summary>
    /// Evaluates the document on the criteria of the readability module
    /// </summary>
    /// <param name="parser">The parser that holds all the data and extraction methods of the document that will be evaluated</param>
    /// <returns>A moduleResponse that holds the readability score of the document</returns>
    public override ModuleResponse Evaluate(DocumentParser parser)
    {
        var forFeedback = new List<(string, string)>();
        float readability = 0.0f;
        int totalLength = 0;
        var paragraphs = parser.GetParagraphs();
        foreach (var par in paragraphs)
        {
            Tensor input = TextToTensor(par);
            Tensor output = Model.forward(input).argmax() + 1;
            var outputClass = output.ToScalar().ToSingle();
            readability += outputClass * par.Count();
            totalLength += par.Count();
            
            if (outputClass > CorrectReadability + 1) forFeedback.Add((par, "The paragraph is too difficult to read: " + outputClass));
        }


        //weighted readability w.r.t. paragraph lengths
        double offset = Math.Abs((readability / totalLength) - CorrectReadability) * 10.0;
        double score = 100.0 - Math.Pow(offset, 1.35);
        if (score < 0)
        {
            score = 0;
        }

        var sortedFeedback = from entry in forFeedback orderby entry.Item1.Length descending select entry;
        
        string feedback = "";
        try
        {
            feedback = FeedbackConstructor.HandlebarsCompile(FeedbackConstructor.feedbackReadability, sortedFeedback.Take(5).ToDictionary(pair => pair.Item1, pair => pair.Item2));
        } catch (Exception e)
        {
            feedback = "Error while constructing feedback. \n";
        }
        
        
        List<ModuleResponse> subModule = new List<ModuleResponse>() { new("Difficulty class 0~9", new decimal(readability / totalLength))};
        return new ModuleResponse(Name, new decimal(score), subModule, feedback); 
    }
    

    /// <summary>
    /// Getter for the readability machine learning model
    /// </summary>
    /// <returns></returns>
    public override nn.Module<Tensor, Tensor> GetModel()
    {
        return new ReadabilityModel();
    }

    /// <summary>
    /// Trains the readability machine learning model with the dataset, print out
    /// the accuracy and save the model at the already specified location
    /// </summary>
    public override void Train()
    { 
        var config = new CsvConfiguration(CultureInfo.InvariantCulture) { Delimiter = ";", MissingFieldFound = null };

        int n = 4000;
        
        IEnumerable<ReadabilityStatistics> records = _CSVreader.ReadCSV<ReadabilityStatistics>(TrainingData);
        
        int index = 0;
        Tensor[] x = records.Select(row =>
        {
            Console.WriteLine(index++);
            return TextToTensor(row.Excerpt);
        }).ToArray();
        Tensor[] y = records
            .Select(
                row =>
                {
                    if (float.TryParse(row.LexileBand, out float number))
                    {
                        return number;
                    }

                    float avg = 0;
                    var matches = Regex.Matches(row.LexileBand, @"\d+");
                    ;
                    foreach (string match in matches)
                    {
                        avg += float.Parse(match);
                    }

                    return avg /= 2.0f;
                })
            .Select(label =>
            {
                int index = (int)(((label / 100) - 1) / 2);
                var arr = new float[10];
                arr[index] = 1.0f;
                return tensor(arr);
            })
            .ToArray();
           
        var learningRate = 0.0015f;
        Model = new ReadabilityModel();
        var loss = nn.CrossEntropyLoss();
        var optimizer = torch.optim.Adam(Model.parameters(), learningRate);

        int trainSize = (int)(0.8f * n);
        var indices = Enumerable.Range(0, n).ToList();

            

        var trainIndices = indices.Take(trainSize);
        var testIndices = indices.Skip(trainSize);

        var xTrain = torch.vstack(trainIndices.Select(i => x[i]).ToList());
        var yTrain = torch.vstack(trainIndices.Select(i => y[i]).ToList());
        var xTest = torch.vstack(testIndices.Select(i => x[i]).ToList());
        var yTest = torch.vstack(testIndices.Select(i => y[i]).ToList());

        for (int i = 0; i < 2000; i++)
        {
            using var output = loss.forward(Model.forward(xTrain), yTrain);
            output.backward();
            optimizer.step();
            optimizer.zero_grad();
        }

        PrintWeights();

        float acc = 0;
        foreach(int idx in testIndices)
        {
            var predictedClass = Model.forward(x[idx]).argmax().item<long>();
            var trueClass = y[idx].argmax().item<long>();
            Console.WriteLine(predictedClass + " vs " + trueClass);
            acc += (predictedClass == trueClass) ? 1 : 0;
        }

        Console.WriteLine("----------------");
        Console.WriteLine("Accuracy overall: " + (acc / testIndices.Count()));

        this.Save();
    }

    /// <summary>
    /// Changes text data from the dataset to a Tensor which the machine learning model can use
    /// </summary>
    /// <param name="str">The text which should be converted to a Tensor</param>
    /// <returns>The created tensor</returns>
    public virtual Tensor TextToTensor(string str)
    {
        return tensor(new[] {
                _featureExtractor.FleschKincaid(str),
                _featureExtractor.GunningFog(str),
                _featureExtractor.ModifierVariety(str),
                _featureExtractor.NonModalVerbsRatio(str),
                _featureExtractor.AgeOfAcquisition(str),
                _featureExtractor.Familiarity(str)
            }, requires_grad: true
        );
    }

    /// <summary>
    /// Method for printing the weights to the console when training the machine learning model
    /// </summary>
    private void PrintWeights()
    {
        Console.WriteLine("------------------\n Module Weights");
        foreach (var p in this.Model.parameters())
        {
            p.print();
        }
        Console.WriteLine("------------------");
    }

}
