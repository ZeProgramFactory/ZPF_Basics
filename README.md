# ZPF_Basics

Shared utility packages targeting .NET Standard 2.0 for broad compatibility and .NET 11 for current applications.

## Features
 * Object, string, enumerable, and collection utilities
 * INI and string-list helpers in the separate `ZPF_TStrings` package
 * `ObservableObject` and `BaseViewModel<T>` MVVM helpers
 * Audit trail logging with text, JSON array, partial JSON, and JSON Lines writers

## Audit trail

`JSONAuditTrailWriter` keeps `FullJSON` as its default format and supports the existing `PartialJSON` format. For append-friendly storage, select `JSONLines`; each entry is written as one UTF-8 JSON record, avoiding a full-file rewrite for every log entry:

```csharp
var writer = new JSONAuditTrailWriter("audit.jsonl", JSONAuditTrailWriter.FileTypes.JSONLines);
AuditTrailViewModel.Current.Init(writer);
await AuditTrailViewModel.Current.WriteAsync(new AuditTrail { Message = "Started" });
```

The built-in text and JSON writers support `WriteAsync`; existing synchronous `IAuditTrailWriter` implementations remain compatible. Persistence and malformed-file errors are surfaced to the caller rather than silently discarded. `Clean()` applies the configured `MaxLines` retention limit.

## Roadmap
[ ] ...


## Changelog  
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
