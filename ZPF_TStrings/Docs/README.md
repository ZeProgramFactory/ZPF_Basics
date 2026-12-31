# ZPF_TStrings

String and INI utilities targeting `.NET Standard 2.0` for broad compatibility and `.NET 11` for current applications.

## Features

- `TStrings`: named values and ordered string collections
- `TIniFile`: INI file loading, saving, sections, names, and values
- JSON conversion and file/stream helpers
- UTF-8 and platform-compatible text file operations

## Build and test

```powershell
dotnet restore ZPF_TStrings/ZPF_TStrings.csproj
dotnet build ZPF_TStrings/ZPF_TStrings.csproj --configuration Release
dotnet test ZPF_Basics_UT/ZPF_Basics_UT.csproj --configuration Release
dotnet pack ZPF_TStrings/ZPF_TStrings.csproj --configuration Release --no-build
```

The package includes assemblies for both `netstandard2.0` and `net11.0`.