using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Data.PropertyGrid;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class FeaturesSelection : Window
    {
        public FeaturesSelection()
        {
            this.InitializeComponent();

            // >> radpropertygrid-features-selection-block_2-cs
            this.propertyGrid.SelectionMode = System.Windows.Controls.SelectionMode.Multiple;
            // << radpropertygrid-features-selection-block_2-cs
        }


        // >> radpropertygrid-features-selection-block_4-cs
        public class ViewModel : ViewModelBase
        {
            private object selectedDefinition;

            public object SelectedDefinition
            {
                get { return selectedDefinition; }
                set
                {
                    if (value != this.selectedDefinition)
                    {
                        this.selectedDefinition = value;
                        this.OnPropertyChanged("SelectedDefinition");
                    }
                }
            }
        }
        // << radpropertygrid-features-selection-block_4-cs

        // >> radpropertygrid-features-selection-block_6-cs
        private void propertyGrid_SelectionChanged(object sender, SelectionChangeEventArgs e)
        {
            var propertyDefinition = e.AddedItems[0] as PropertyDefinition;
            MessageBox.Show($"You selected property definition with DisplayName: {propertyDefinition.DisplayName}");
        }
        // << radpropertygrid-features-selection-block_6-cs

    }
}