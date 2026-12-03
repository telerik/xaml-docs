using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Automation.Peers;
using Telerik.Windows.Input.Touch;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.Data.PropertyGrid;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class Performance : Window
    {
        ObservableCollection<object> largeCollectionOfPropertyDefinitions;
        RadPropertyGrid propertyGrid;
        public Performance()
        {
            this.InitializeComponent();
            // >> radpropertygrid-performance-block_3-cs
            this.propertyGrid.PropertyDefinitions.SuspendNotifications();
            foreach (PropertyDefinition propertyDefinition in largeCollectionOfPropertyDefinitions)
            {
                this.propertyGrid.PropertyDefinitions.Add(propertyDefinition);
            }
            this.propertyGrid.PropertyDefinitions.ResumeNotifications();
            // << radpropertygrid-performance-block_3-cs
        }

        class App
        {
            // >> radpropertygrid-performance-block_1-cs
            public App()
            {
                AutomationManager.AutomationMode = AutomationMode.Disabled;
                this.InitializeComponent();
            }
            // << radpropertygrid-performance-block_1-cs
            void InitializeComponent()
            {

            }
        }
        class Wrapper
        {
            class App
            {
                // >> radpropertygrid-performance-block_2-cs
                public App()
                {
                    TouchManager.IsEnabled = false;
                    this.InitializeComponent();
                }
                // << radpropertygrid-performance-block_2-cs
                public void InitializeComponent()
                {
                }
            }
        }
    }
}