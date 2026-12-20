# .NET-DEVELOP
This is my place to I will to learn .net so C# is my target into this time and this repository
## INSTALL SDK 
### FIND SDK
the microsoft documentation it, they show us a resource urls list to download sdk binary files, so, we can to take us prefer option and download. Resources[https://learn.microsoft.com/en-us/dotnet/core/install/linux-scripted-manual#manual-install]
## EXTRACT FILES
### LINUX
We download the fail .tar.gz so we used the extract to gz files so the next lines is the command to extract files.
```bash
tar -xgf dotnet-sdk-[version].tar.gz -C [destino_carpeta]
```
## SOURCE ENVIROMENT VARIABLES
The next step to after the process install SDK, is necessary to add it into Enviroment Variable : PATH so our machine recognize this kit.
```bash
export PATH="$HOME/[destino_carpeta]:$PATH"
```
we can to verify with the commmand
```bash
dotnet --version
```
## CREATE PROJECT CONSOLE
we can to use the next command to CLI Project.
Command *new* is to create projects *.NET*.
Template *console* is of CLI projects.
Option *-o* to describe the output project path.
```bash
dotnet new console -o [project_folder]
```
