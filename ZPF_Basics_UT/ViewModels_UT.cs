using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ZPF;

namespace ZPF_Basics_UT
{
   [TestClass]
   public class ViewModels_UT
   {
      [TestMethod]
      public void ObservableObject_NotifiesOnlyWhenValueChanges()
      {
         var model = new TestObservableObject();
         var notifications = new List<string>();
         model.PropertyChanged += (sender, args) => notifications.Add(args.PropertyName);

         model.Value = 5;
         model.Value = 5;

         CollectionAssert.AreEqual(new[] { "Value" }, notifications);
      }

      [TestMethod]
      public void RelayCommand_RespectsCanExecuteAndPassesParameter()
      {
         bool enabled = false;
         object executedParameter = null;
         var command = new BaseViewModel<TestViewModel>.RelayCommand(
            parameter => executedParameter = parameter,
            parameter => enabled);

         Assert.IsFalse(command.CanExecute(null));
         enabled = true;
         Assert.IsTrue(command.CanExecute(null));
         command.Execute("payload");

         Assert.AreEqual("payload", executedParameter);
      }

      private sealed class TestViewModel : BaseViewModel<TestViewModel>
      {
      }

      private sealed class TestObservableObject : ObservableObject
      {
         private int value;

         public int Value
         {
            get => value;
            set => SetField(ref this.value, value);
         }
      }
   }
}
