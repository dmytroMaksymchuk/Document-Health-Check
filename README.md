# Document Health Check

![coverage](https://gitlab.ewi.tudelft.nl/cse2000-software-project/2022-2023-q4/cluster19/document-health-check/document-health-check/badges/dev/coverage.svg)

## Description
Document Health Check is a proof-of-concept tool that aims to provide a way to automatically determine the maintainability of a document. The maintainability is scored based on certain pre-made [modules](#modules) but is easily [extendable](#adding-new-modules)) with new ones.  

## Requirements
To use this application, the following dependencies are required.
- [.NET 7.0 or later](#installing-net)
- [Python 3](#installing-python)
- [NodeJS](#installing-nodejs)

When all these requirements are satisfied, information on running the project can be found in the [usage section](#how-to-use)

### Installing .NET
For windows .NET can be downloaded [here](https://dotnet.microsoft.com/en-us/download)  
For linux run:
```bash
sudo apt install dotnet-runtime-7.0 dotnet-sdk-7.0
```
Afterwards the necessary dependencies can be downloaded by navigating to the project root and running:
```bash
dotnet restore
```

### Installing Python
The python runtime environment can be downloaded from the Microsoft store on Windows.  
For linux run:
``` bash
sudo apt install python3
```
Note that for the application to work, python needs to be added to the system PATH under the name ```py```.
After this, the necessary dependencies can be downloaded by navigating to the webapi directory and running:
```bash
pip install -r Requirements.txt
```

### Installing NodeJS
NodeJS can be downloaded [here](https://nodejs.org/en/download) or by running:
```bash
sudo apt install nodejs
```
Afterwards the necessary dependencies can be downloaded by navigating to the reactapp directory and running:
```bash
npm install
```

## How to use
After installing the necessary [requirements](#requirements) the application can be launched.  

The application consists of 2 parts: front- and back-end. These are separate application that are launched independently of each other and communicate over HTTP.  
The front-end is launched by navigating to the reactapp directory and running:
```bash
npm start
```
The back-end is launched by navigating to the webapi directory and running:
```bash
dotnet run
```

## Modules
Out-of-the-box the following 4 modules are included:
- Readability
- Duplication detection
- Completeness
- Formal writing style

### Readability
This module uses a [multinomial logistic regression](https://en.wikipedia.org/wiki/Multinomial_logistic_regression) model to assign a grade level to an arbitrary piece of English text. This grade is mapped to a score between 0 and 100 based on empirical model performance on Netcompany documents.  
This model is trained on the [CLEAR](https://github.com/scrosseye/CLEAR-Corpus) dataset.


#### Duplication detection
To detect semantic duplication within a document we trained a [SkipGram](https://towardsdatascience.com/skip-gram-nlp-context-words-prediction-algorithm-5bbf34f84e0c) [subsampling](https://en.wikipedia.org/wiki/Sampling_(statistics)) word2vec model.
This model compares the semantic similarity between words by representing them as vectors.
Based on the amount of semantic duplication in a document, a final scored is determined based on penalization.
This model is trained on the [WikiText-103 dataset](https://paperswithcode.com/dataset/wikitext-103) in addition to Netcompany data.


### Completeness
A document is complete when it contains all necessary information.  
To detect for this, the [duplication detection model](#duplication-detection) is reused. By comparing how similar the contents of a document are to a predefined template, missing sections can be identified. To add custom templates, modify the following file: ```document-health-check/webapi/Data/documentproperties.json```


Additionally, static information about a document is checked to see if it conforms to Netcompany guidelines.

### Formal writing style
This model assesses the writing style of a document and gives a score based on how formal it is.
This is implemented using a [pre-trained model](https://github.com/PrithivirajDamodaran/Styleformer).

## Training modules
Modules that use machine learning can be trained additionally. All machine learning modules have a unique Train method that can be invoked by running:
```bash
dotnet run train ModuleName
```

## Adding new modules
To add new modules, the following steps need to be followed.

First make a class that will represent your new model, in this example let's call is ``ExampleModule.cs``.  
Add the following annotation to your class. 
```csharp
[DocumentModule]
class yourClass {}
```
Adding this dependency makes it so the back-end automatically detects your module and loads it into the application and also informs the front-end about this.

Now, a few different paths can be taken depending on what exactly you want your model to do.
Specifically:

- [Machine learning model with TorchSharp](#machine-learning-model-torchshap)
- [Machine learning model with Python](#machine-learning-model-python)
- [Anything else](#anything-else)

### Machine learning model (TorchSharp)
If you want your model to use machine learning, and you want to use TorchSharp, make ``ExampleModule.cs`` implement the AbstractTorchSharpModule. 
This interface makes you override the following: 
- Name of the model (this is used to select a module when evaluating a document)
- ModelPath (this is where your model will be serialized to and loaded from)
- Evaluate(DocumentParser) (this is used to evaluate a document)
- Train() (this is called to train the model)

When you are making a TorchSharp module, you need to make your constructor take an instance of the ```ModelLoader``` class.
Extending from this TorchSharp module specifically will give you access to a class field called _model of type ``nn.Module<T,T>``, this is specifically used by TorchSharp to perform machine learning training and inference.

Now to actually make the machine learning model one needs to make a class representing the model architecture, this class should extend from ``nn.Module<T,T>`` and be defined according to the [TorchSharp documentation](https://github.com/dotnet/TorchSharpExamples), although often the more elaborate [Pytorch documenation](https://pytorch.org/docs/stable/index.html) can also be used.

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
It is important to note that this is a simplified example and that depending on our type of machine learning model this might look wildly different, for example if you do unsupervised learning there is no Y_train. For more detail on your specific use case, consult the [TorchSharp documentation](https://github.com/dotnet/TorchSharpExamples).


Secondly, the Evaluate method. This method receives a DocumentParser from the application, which provides convenience methods to interact with the supplied files. The Evaluate method is responsible for generating a final score, this is done by extracting relevant textual features from the DocumentParser, wrapping these in a TorchSharp Tensor and passing them to your TorchSharp model with ``_model.forward(tensor)``.  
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
Again, keep in mind that this structure might not be applicable to all types of ML models, and you are free to discard this structure in favour of something more applicable, this serves only as a simple guide. The only applicable restraint is the return type, being ModuleResponse.

### Machine learning model (Python)
Often time writing a machine learning model in Python is easier than doing it in C# because of type strictness or other convenience features Python might offer.
For this, we have created a way to integrate Python usage into our C# modules.

To use this you first create a module and let it implement the IModule interface, for this interface you have to override the following:
- Name of the model (this is used to select a module when evaluating a document)
- Evaluate(DocumentParser) (this is used to evaluate a document)
- Train() (this is called to train the model)

When implementing a Python model, constructor needs to take an instance of the ```PythonProcessFactory``` class. This dependency is provided to your constructor, and it is used to interface with python.

Note that in some cases the Train() method might not be needed because you for example trained the model separately through Python itself, in this case you can make the train method just return instantly. 

The module will look something like this:
```csharp
public class ExampleModule : IModule
{
    string Name = "ModuleName";

    private PythonProcessFactory pyFactory;
    
    public ExampleModule(PythonProcessFactory pyFactory) : base()
    {
        this.pyFactory = pyFactory;
    }

    public ModuleResponse Evaluate(DocumentParser parser)
    {
        string path = "python path";

        var input; // input after (possible) pre-processing the parser

        var process = pyFactory.Build(path, input...);
        process.Start(); // Starts the python

        var output = process.Read<DTO>();

        return new ModuleResponse(this.Name, new Decimal(output))
    } 
} 
```
In the above example, a python process is invoked by using the Start() method and the output of the python script is read by using theRead method. Reading the output from a python script requires the python script to print its output in JSON format which the Read method consumes according to a specified DTO.

The Train method conforms to the same standards as the described Evaluate method. By using the ```PythonProcessFactory``` your training can be delegated to any python script in the same way.

### Anything else
Different types of modules can be made in any way imaginable. To make sure your module is still recognized by the system, make sure to annotate it with the ```[DocumentModule]``` annotation and that it extends the ```IModule``` interface.

## Authors and acknowledgment
This project was made possible by Netcompany and we greatly appreciate this opportunity.
The development was done by the following students:
- Glenn Weeland
- Maarten van der Weide
- Tudor Andrei
- Dmytro Maksymchuk
- Ana Batrineanu

## Project status
This project was delivered as-is and will no longer be maintained.