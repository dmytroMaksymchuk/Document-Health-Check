# Document Health Check

![coverage](https://gitlab.ewi.tudelft.nl/cse2000-software-project/2022-2023-q4/cluster19/document-health-check/document-health-check/badges/dev/coverage.svg)

## Description
Document Health Check is a proof-of-concept tool that aims to provide a way to automatically determine the maintainability of a document. The maintainability is scored based on certain pre-made [modules](www.google.nl) but is easily [extendable](www.google.nl)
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


Use examples liberally, and show the expected output if you can. It's helpful to have inline the smallest example of usage that you can demonstrate, while providing links to more sophisticated examples if they are too long to reasonably include in the README.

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
