using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.Generic;
using System.Windows.Input;
using Telerik.Windows.Controls.Data.DataForm;
using Telerik.Windows.Controls.Data;

namespace WpfApplication.SamplesCS.DataForm
{
    public partial class FeaturesKeyboardSupport : Window
    {
        public FeaturesKeyboardSupport()
        {
            this.InitializeComponent();
        }
    }

    // >> raddataform-features-keyboard-support-example_1_creating_a_custom_keyboardcommandprovider-cs
    public class CustomKeyboardCommandProvider : DataFormCommandProvider
    {
        public CustomKeyboardCommandProvider()
            : base(null)
        {
        }
        public CustomKeyboardCommandProvider(RadDataForm dataForm)
            : base(dataForm)
        {
            this.DataForm = dataForm;
        }
        public override List<DelegateCommandWrapper> ProvideCommandsForKey(KeyEventArgs args)
        {
            List<DelegateCommandWrapper> actionsToExecute = base.ProvideCommandsForKey(args);
            if (args.Key == Key.Right)
            {
                actionsToExecute.Clear();
                actionsToExecute.Add(new DataFormDelegateCommandWrapper(RadDataFormCommands.MoveCurrentToNext, this.DataForm));
                actionsToExecute.Add(new DataFormDelegateCommandWrapper(RadDataFormCommands.BeginEdit, this.DataForm));
            }
            if (args.Key == Key.Left)
            {
                actionsToExecute.Clear();
                actionsToExecute.Add(new DataFormDelegateCommandWrapper(RadDataFormCommands.MoveCurrentToPrevious, this.DataForm));
                actionsToExecute.Add(new DataFormDelegateCommandWrapper(RadDataFormCommands.BeginEdit, this.DataForm));
            }
            if (actionsToExecute.Count > 0)
            {
                actionsToExecute.Add(new DataFormDelegateCommandWrapper(new Action(() => { this.DataForm.AcquireFocus(); }), 100, this.DataForm));
                args.Handled = true;
            }
            return actionsToExecute;
        }
    }
    // << raddataform-features-keyboard-support-example_1_creating_a_custom_keyboardcommandprovider-cs

    public partial class FeaturesKeyboardSupport
    {
        private void SetCommandProviderExample2()
        {
            // >> raddataform-features-keyboard-support-example_2_set_the_commandprovider_property-cs
            this.RadDataForm1.CommandProvider = new CustomKeyboardCommandProvider(this.RadDataForm1);
            // << raddataform-features-keyboard-support-example_2_set_the_commandprovider_property-cs
        }
    }

    // >> raddataform-features-keyboard-support-example_3_setting_the_enablebuiltinnavigation_property_to_false-cs
    public class NoBuiltInNavigationKeyboardCommandProvider : DataFormCommandProvider
    {
        public NoBuiltInNavigationKeyboardCommandProvider()
            : base(null)
        {
        }
        public NoBuiltInNavigationKeyboardCommandProvider(RadDataForm dataForm)
            : base(dataForm)
        {
            this.DataForm = dataForm;
            this.EnableBuiltInNavigation = false;
        }
    }
    // << raddataform-features-keyboard-support-example_3_setting_the_enablebuiltinnavigation_property_to_false-cs

    // >> raddataform-features-keyboard-support-example_4_setting_the_shouldprocesshandledevents_to_false-cs
    public class ProcessHandledEventsKeyboardCommandProvider : DataFormCommandProvider
    {
        public ProcessHandledEventsKeyboardCommandProvider()
            : base(null)
        {
        }
        public ProcessHandledEventsKeyboardCommandProvider(RadDataForm dataForm)
            : base(dataForm)
        {
            this.DataForm = dataForm;
            this.ShouldProcessHandledEvents = false;
        }
    }
    // << raddataform-features-keyboard-support-example_4_setting_the_shouldprocesshandledevents_to_false-cs
}