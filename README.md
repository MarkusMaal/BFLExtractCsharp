# BFLExtractCsharp

This is an implementation of a BFL extractor for use with Colin McRae Rally 2.0 (PC) game files written in C# programming language and it also includes a BFL pattern for use in ImHex hex editor.

**Note**: Sounds/surface.bfl extraction is not supported yet.

## Building

Prerequisites:

* .NET 10.0 SDK
* Native build tool (e.g. in Linux that should be gcc or cmake)
* *Optional:* For Windows multi-architecture cross-building, C++ development workflow setup with Visual Studio installer 

After cloning the repository and switching to its directory, a native executable can be built by running the following command:

`dotnet publish . -c Release -o out -p:PublishReadyToRun=true -p:PublishSingleFile=true -p:PublishTrimmed=true --self-contained true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugSymbols=false`

## Usage

This program allows you to pass multiple .bfl files as arguments. The extracted files will be placed into `bfl name without extension_extracted` subdirectory.

Examples:

Extract single container: `BFLExtractCsharp com640.bfl` (output dir will be com640_extracted)

Extract multiple containers: `BFLExtractCsharp com640.bfl common.bfl` (output dirs will be com640_extracted and common_extracted)

## Pattern usage

The ImHex hex editor patterns are stored in the patterns/ folder.

To import these to ImHex, do the following:

* Open Extras > Settings
* Go to Folders
* Add a folder - point to the location of the **repository**, not the patterns folder
* Re-launch ImHex
* Decompress a .bfl file (any archiving tool that supports gzip should work)
* Open a decompressed bfl file in ImHex
* You should now be prompted to use a pattern, hit "Yes" to use it
* You can also analyze the individual files by doing the following:
  * Make sure View > Pattern Data is checked
  * Click the tree icon at the top right of the "Pattern Data" tool window
  * You should see a list of files. Double-clicking one of them will open that file in a separate tab.

## Credits

* [AdTec224/BFLExtract](https://github.com/AdTec224/BFLExtract) - the original C++ version
* [CMR2Decomp/CMR2Decomp](https://github.com/CMR2Decomp/CMR2Decomp) - BFL.h (format reference)
* [icsharpcode/SharpZipLib](https://github.com/icsharpcode/SharpZipLib) - GZip library for C#