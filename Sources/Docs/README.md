# ZPF_Basics

.NET utility package targeting `.NET Standard 2.0` for broad compatibility and `.NET 11` for current applications.

## Features

- Object, string, enumerable, collection, database attribute, and regular-expression utilities
- `ObservableObject`, `BaseViewModel<T>`, and `RelayCommand` MVVM helpers
- Audit trail writers for text, full JSON, partial JSON, and append-friendly UTF-8 JSON Lines

## Audit trail

`JSONAuditTrailWriter` uses `FullJSON` by default and also supports `PartialJSON`. Use `JSONLines` for append-friendly persistence:

```csharp
var writer = new JSONAuditTrailWriter("audit.jsonl", JSONAuditTrailWriter.FileTypes.JSONLines);
AuditTrailViewModel.Current.Init(writer);
await AuditTrailViewModel.Current.WriteAsync(new AuditTrail { Message = "Started" });
```

The built-in text and JSON writers implement `IAsyncAuditTrailWriter`. Existing implementations of `IAuditTrailWriter` remain compatible. Persistence and malformed-file errors are propagated to the caller.

## Build and test

```powershell
dotnet restore Sources/ZPF_Basics.csproj
dotnet build Sources/ZPF_Basics.csproj --configuration Release
dotnet test ZPF_Basics_UT/ZPF_Basics_UT.csproj --configuration Release
dotnet pack Sources/ZPF_Basics.csproj --configuration Release --no-build
```

## Changelog

### Version 2.1.1.20 - 31/12/2026

- Added `.NET 11` alongside `.NET Standard 2.0`.
- Added async audit writes and UTF-8 JSON Lines persistence.
- Added concurrent write protection and explicit persistence/error propagation.
- Fixed `AuditTrail.FromHere` stack capture and legacy build warnings.

### Version 2.1.1.3 - 08/03/2025
* Downgrade to .Net Standard 2.0 for compatibility with Xamarin.Forms, ...

### Version 2.1.1.0 - 21/02/2025
* ObservableObject
* new implementation of BaseViewModel
  *  add implementation of Singleton
  *  add commands

```csharp
public class yourViewModel : BaseViewModel<yourViewModel>
{
   public ICommand SimpleCommand { get; } 

   public yourViewModel()
   {
      SimpleCommand = new RelayCommand(ExecuteSimpleCommand, CanExecuteSimpleCommand);
   }

   public string Hello()
   {
      return "Hello World!";
   }

   public string Toto { get => _toto; set => SetField(ref _toto, value); }
   string _toto = "toto";


   private void ExecuteSimpleCommand(object parameter)
   {
      // Your command execution logic here
      Console.WriteLine("SimpleCommand executed with parameter: " + parameter);
   }

   private bool CanExecuteSimpleCommand(object parameter)
   {
      // Your logic to determine if the command can execute
      return true; // or some condition
   }
}


public class yourClass
{
   public void yourCode()
   {
      yourViewModel.Current.Hello();

      yourViewModel.Current.Toto = "titi";
   }
}
```

### Version 2.0.0.8 - 29/10/2020
 * Add: AuditTrail.WithStack() & AuditTrail.FromHere()


### Version 1.1.11 - 05/2020
 * Add: NameValue_DateTime


### Version 1.1.10 - 09/2019
 * Add: DB_Attributes.TableNameAttribute
 * Add: EnumerableExtensions


### Version 1.1.9 - 08/2019
 * NameValue: override string ToString()
 * Open source ...
 * Code review ...
 * Add some unit tests ...
   

### Version 1.1.6 - 07/2019  
 * Comming out ...
