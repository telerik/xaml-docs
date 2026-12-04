using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Data;
using Telerik.Windows.Controls.Data.PropertyGrid;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class FeaturesKeyboardSupport : Window
    {
        public FeaturesKeyboardSupport()
        {
            this.InitializeComponent();
            // >> radpropertygrid-features-keyboard-support-block_3-cs
            this.RadPropertyGrid.CommandProvider = new CustomKeyboardCommandProvider(this.RadPropertyGrid);
            // << radpropertygrid-features-keyboard-support-block_3-cs

            // >> radpropertygrid-features-keyboard-support-block_7-xaml
            Telerik.Windows.Controls.TextSearch.AutoCompleteTimeout = new TimeSpan(1500);
            // << radpropertygrid-features-keyboard-support-block_7-xaml
        }





        // >> radpropertygrid-features-keyboard-support-block_8-cs
        public class CustomKeyboardCommandProviderWithoutNavigation : PropertyGridCommandProvider
        {
            public CustomKeyboardCommandProviderWithoutNavigation()
                : base(null)
            {
            }
            public CustomKeyboardCommandProviderWithoutNavigation(RadPropertyGrid propertyGrid)
                : base(propertyGrid)
            {
                this.PropertyGrid = propertyGrid;
                this.EnableBuiltInNavigation = false;
            }
        }
        // << radpropertygrid-features-keyboard-support-block_8-cs

    }
    // >> radpropertygrid-features-keyboard-support-block_1-cs
    public class CustomKeyboardCommandProvider : PropertyGridCommandProvider
    {
        public CustomKeyboardCommandProvider()
            : base(null)
        {
        }
        public CustomKeyboardCommandProvider(RadPropertyGrid propertyGrid)
            : base(propertyGrid)
        {
            this.PropertyGrid = propertyGrid;
        }
        public override List<DelegateCommandWrapper> ProvideCommandsForKey(KeyEventArgs args)
        {
            List<DelegateCommandWrapper> actionsToExecute = base.ProvideCommandsForKey(args);
            if (args.Key == Key.Tab)
            {
                actionsToExecute.Clear();
                actionsToExecute.Add(new PropertyGridDelegateCommandWrapper(RadPropertyGridCommands.MoveToNext, this.PropertyGrid));
                if (!this.PropertyGrid.SelectedPropertyDefinition.IsExpanded)
                {
                    actionsToExecute.Add(new PropertyGridDelegateCommandWrapper(RadPropertyGridCommands.ExpandCurrentField, this.PropertyGrid));
                }
            }
            if (args.Key == Key.Tab && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                actionsToExecute.Clear();
                actionsToExecute.Add(new PropertyGridDelegateCommandWrapper(RadPropertyGridCommands.MoveToPrevious, this.PropertyGrid));
                if (!this.PropertyGrid.SelectedPropertyDefinition.IsExpanded)
                {
                    actionsToExecute.Add(new PropertyGridDelegateCommandWrapper(RadPropertyGridCommands.ExpandCurrentField, this.PropertyGrid));
                }
            }
            return actionsToExecute;
        }
    }
    // << radpropertygrid-features-keyboard-support-block_1-cs
}