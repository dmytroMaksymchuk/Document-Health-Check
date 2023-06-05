# Document Health Check

![coverage](https://gitlab.ewi.tudelft.nl/cse2000-software-project/2022-2023-q4/cluster19/document-health-check/document-health-check/badges/dev/coverage.svg)

## Description
Document Health Check is a proof-of-concept tool that aims to provide a way to automatically determine the maintainability of a document. The maintainability is scored based on certain pre-made [modules](#modules) but is easily [extendable](#how-to-add-modules)
) with new ones.  

## Installation
To use this application there are a few prerequisits to keep in mind:
- [.NET 7.0 or later](#installing-net)
- [Python 3](#installing-python)

When all these requirements are satisfied, information on running the project can be found at the [Usage section](#how-to-use)

### Installing .NET
For windows .NET can be downloaded [here](https://dotnet.microsoft.com/en-us/download)  
For linux (using APT) run:
```bash
sudo apt-get install dotnet-runtime-7.0 dotnet-sdk-7.0
```
Afterwards the necessary dependencies can be download by navigating to the project root and running:
```
dotnet restore
```

### Installing Python
The python runtime environment can be downloaded from the microsoft store on windows.  
For linux (using APT) run:
``` 
sudo apt install python3
```
After this the necessary dependencies can be downloaded by navigating to the {root}/webapi/ directory and running:
```
pip install -r Requirements.txt
```


## How to use
To launch the application containing the document processing logic run the following command in the {root}/webapi/ directory:
```
dotnet run
```

The application now exposes the following [endpoints](#endpoints):
- [submit](#submit)
- [getModules](#getmodules)

### Usage control flow
First a [get request](#getmodules-get-apimodule) is made to fetch the available modules. The response will be a JSON list of strings representing the names of the modules that are available for selection.  

After this a document can be submitted and a subset of available modules should be selected.

To do this we make a [post request](#submit-post-apidocument).

This post request will inform you of the score your document received and how the weighted module components weighed into that final score.

## Endpoints
Communication with the application is
 done through the following RESTful API endpoints. 

---
### submit (POST /api/document)

This endpoint is used to submit a document for evaluation. This endpoint takes 2 body parameters:
- A File, specifically any file type as supported by the concrete DocumentParser implementations
- A mapping of (ModuleName -> Weight): This mapping is used to select which modules to score the given file on, and with what weights.  

Example request body:

![example-request-body](/resources/example-post-body.png)

Example response body:  

![example-response-body](/resources/example-post-response.png)  

Some important constraints to keep in mind is that the weights of all the selected modules should add up to 1 and the names given in the "moduleWeights" section should exactly match those queried in the [get request](#getmodules-get-apimodule).

---

### getModules (GET /api/module)
The getModules endpoint is used to query the system for which modules are currently loaded and can be used for evaluating documents.

This endpoint takes no parameters.

Example response body:

![example-response-body](/resources/example-get.png)

---
Further detailed reading on the RESTful API endpoints can be done [here](www.google.nl)

## Modules
Out-of-the-box the following 4 modules are included:
- Readability
- Consiceness
- Consistancy
- Completeness

### Readability
This module uses a [multinomial logistic regression](https://en.wikipedia.org/wiki/Multinomial_logistic_regression) model to assign a grade level to  an arbitrary piece of English text. This grade is mapped to a score between 0 and 10 based on emperical model performance on Netcompany documents.  
This model is trained on the [CLEAR](https://github.com/scrosseye/CLEAR-Corpus) dataset.

### Additional training
To train the readability module yourself small modifications might be necesarry depending on how you want to approacht this.

One option would be to replace the cear.csv file located in ```webapi/Data``` and making sure your data has the same formatting as what is in there.

A more customizable and hands-on approach is to create a DTO (like the cearModel.cs) conforming to a csv file with training text and corresonding label data and then in the train() method applying the following change.
```
using (var streamReader = new StreamReader("./Data/cear.csv"))
...
records = csvReader.GetRecords<CearModel>().ToList().Take(N);
```
To
```
using (var streamReader = new StreamReader("<Path to new CSV>"))
...
records = csvReader.GetRecords<YourModel>().ToList().Take(N);
```

And subsequently changing the following code to respect the naming convention of your DTO's fields.

```
Tensor[] X = records.Select(row =>
{
    Console.WriteLine(index++);
    return Text2Tensor(row.Excerpt); 
    // Change Excerpt to reflect naming of your DTO training text field.
}).ToArray();
```

And 

```
// Change LexileBand to reflect naming of your DTO's label field
if (float.TryParse(row.LexileBand, out float number))
```

After these changes are applied the training itself can be initiated by running the following:

```
dotnet run train Readability
```

The benefit of changing the model in this way is that our defined feature extraction methods in ```FeatureExtractorService.cs``` are reused.

### Consiceness
There are two machine learning models, that together, determine the consiceness score of a document:
- Duplication detection
- Writing style assessment

#### Duplication detection
To detect semantic duplication within a document we trained a [SkipGram](https://towardsdatascience.com/skip-gram-nlp-context-words-prediction-algorithm-5bbf34f84e0c) [subsampling](https://en.wikipedia.org/wiki/Sampling_(statistics)) word2vec model.
This model compares the semantic similarity between words by representing them as N-dimensional vectors (where N is a hyperparameter set at 300).
Based on the amount of semantic duplication in a document a final scored is determined based on penelization.
This model is trained on the [WikiText-103 dataset](https://paperswithcode.com/dataset/wikitext-103).

### Additional training
Since the duplication detection model is unsupervised one needs only add more data, no labeling is required.

To train the duplication model on more data you only need to add more .docx documents inside of the ``webapi/DocumentModule/Implementations/DuplicationDetection/PythonModel/documents`` directory.

Afterwards training can be started by running 
```
dotnet run train Consistency
```


#### Writing style assessment.


## Adding new modules
To add new modules a steps need to be followed.

First make a class that will represent your new model, in this example lets call is ``ExampleModule.cs``.

Now a few different paths can be taken depending on what exactly you want your model to do.
Specifically:

- [Machine learning model with TorchSharp](#machine-learning-model-torchshap)
- [Machine learning model with Python](#machine-learning-model-python)
- Anything else

### Machine learning model (TorchShap)
If you want your model to use machine learning and you want to use TorchSharp you can make ``ExampleModule.cs`` implement the AbstractTorchSharpModule. 
This interface makes you override the following: 
- Name of the model (this is used to select a module when evaluating a document)
- ModelPath (this is where your model will be serialized to and loaded from)
- Evaluate(DocumentParser) (this is used to evaluate a document)
- Train() (this is called to train the model)

Extending from this TorchSharp module specifically will give you access to a class field called _model of type ``nn.Module<T,T>``, this is specifically used by TorchSharp to perform machine learning training and inference.

Now to actually make the machine learning model one needs to make a class representing the model architecture, this class should extend from ``nn.Module<T,T>`` and be defined according to the [TorchSharp documentation](https://github.com/dotnet/TorchSharpExamples), altough often the more elaborate [Pytorch documenation](https://pytorch.org/docs/stable/index.html) can also be used.

Given this class representing the model, the Evaluate and Train methods need to be overridden. 

Firstly, the Train method. This method is responsible for taking your defined TorchSharp model, training it and serializing the final model and storing it at the location specified in the ModelPath field. This method can be represented as follows:

```csharp
public override void Train()
{
    this._model = new YourTorchSharpModel();

    var X_train, Y_train = getYourData();
    var optimizer = new SomeOptimizer(); // From TorchSharp

    for (var epoch in epochs)
    {
        using var output = loss.forward(_model.forward(x_train), y_train);
        output.backward();
        optimizer.step();
        optimizer.zero_grad();
    }

    this.Save() // This is important, and should be included, this makes the evaluate method be able to deserialize the model.
}
```
It is important to note that this is a simplefied example and that depending on our type of machine learning model this might look wildly different, for example if you do unsupervised learning there is no Y_train. For more detail on your specific use case consult the [TorchSharp documentation](https://github.com/dotnet/TorchSharpExamples).


Secondly, the Evaluate method. This method recieves a DocumentParser from the application which provides convenience methods to interact with the supplied files. The Evaluate method is responsible for generating a final score, this is done by extracting relevant textual features form the DocumentParser, wrapping these in a TorchSharp Tensor and passing them to your TorchSharp model with ``_model.forward(tensor)``.  
The evaluate method can be roughly represented as follows:
```csharp
public override ModuleResponse Evaluate(DocumentParser parser)
{
    var inputTensor = new Tensor(
        // Your relevant features extracted from the document via the parser
    );

    var outputTensor = _model.forwad(inputTensor); // Your model's output

    var result; //The resulting score after (possible) post-processing of your outputTensor

    return new ModuleResponse(this.Name, new decimal(result)) // Required by the interface
}
```
Again, keep in mind that this structure might not be applicable to all types of ML models and you are free to discard this structure in favor of something more applicable, this serves only as a simple guide. The only applicable restraint is the return type being ModuleResponse.

### Machine learning model (Python)
Often time writing a machine learning model in Python is easier than doing it in C# because of type strictness or other convinience features Python might offer.
For this we have created a way to integrate Python usage into our C# modules.

To use this you first create a module and let it implement the IModule interface, for this interface you have to override the following:
- Name of the model (this is used to select a module when evaluating a document)
- Evaluate(DocumentParser) (this is used to evaluate a document)
- Train() (this is called to train the model)

Note that in some cases the Train() method might not be needed because you for example trained the model seperatly through Python itself, in this case you can make the train method just return instantly. 

The module will look something like this:
```csharp
public class ExampleModule : IModule
{
    string Name = "Example";
    private PythonScriptService scriptService;
    
    public ExampleModule() : base()
    {
        this.scriptService = new PythonScriptService();
    }

    public ModuleResponse Evaluate(DocumentParser parser)
    {
        string path = "python path";

        var input; // input after (possible) pre-processing the parser

        scriptService.InvokePythonScript(path, input...);

        var result = scriptService.GetFromOutput<YourDTO>();

        var output; // output after (possble) post-processing

        return new ModuleResponse(this.Name, new Decimal(output))
    } 
} 
```
In the above a path to a Python script is defined
## Support
Tell people where they can go to for help. It can be any combination of an issue tracker, a chat room, an email address, etc.

## Roadmap
If you have ideas for releases in the future, it is a good idea to list them in the README.

## Contributing
State if you are open to contributions and what your requirements are for accepting them.

For people who want to make changes to your project, it's helpful to have some documentation on how to get started. Perhaps there is a script that they should run or some environment variables that they need to set. Make these steps explicit. These instructions could also be useful to your future self.

You can also document commands to lint the code or run tests. These steps help to ensure high code quality and reduce the likelihood that the changes inadvertently break something. Having instructions for running tests is especially helpful if it requires external setup, such as starting a Selenium server for testing in a browser.

## Authors and acknowledgment
Show your appreciation to those who have contributed to the project.

## License
For open source projects, say how it is licensed.

## Project status
If you have run out of energy or time for your project, put a note at the top of the README saying that development has slowed down or stopped completely. Someone may choose to fork your project or volunteer to step in as a maintainer or owner, allowing your project to keep going. You can also make an explicit request for maintainers.
