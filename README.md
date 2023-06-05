# Document Health Check

![coverage](https://gitlab.ewi.tudelft.nl/cse2000-software-project/2022-2023-q4/cluster19/document-health-check/document-health-check/badges/dev/coverage.svg)

## Description
Document Health Check is a proof-of-concept tool that aims to provide a way to automatically determine the maintainability of a document. The maintainability is scored based on certain pre-made [modules](#modules) but is easily [extendable](#how-to-add-modules)
) with new ones.  

## Installation
To use this application there are a few prerequisits to keep in mind:
- [.NET 7.0 or greater](#installing-net)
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

### Control flow
First a [get request](#getmodules-get-apimodule) is made to fetch the available modules. The response will be a JSON list of strings representing the names of the modules that are available for selection.  

After this a document can be submitted and a subset of available modules should be selected.

To do this we make a [post request](#submit-post-apidocument).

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

### Consiceness
There are two machine learning models, that together, determine the consiceness score of a document:
- Duplication detection
- Writing style assessment

#### Duplication detection
To detect semantic duplication within a document we trained a [SkipGram](https://towardsdatascience.com/skip-gram-nlp-context-words-prediction-algorithm-5bbf34f84e0c) [subsampling](https://en.wikipedia.org/wiki/Sampling_(statistics)) word2vec model.
This model compares the semantic similarity between words by representing them as N-dimensional vectors (where N is a hyperparameter set at 300).
Based on the amount of semantic duplication in a document a final scored is determined based on penelization.
This model is trained on the [WikiText-103 dataset](https://paperswithcode.com/dataset/wikitext-103).

#### Writing style assessment.

## Adding custom modules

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
