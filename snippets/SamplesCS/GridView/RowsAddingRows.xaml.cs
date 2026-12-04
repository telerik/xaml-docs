using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class RowsAddingRows : Window
    {
        public RowsAddingRows()
        {
            this.InitializeComponent();
        }

        // >> radgridview-rows-adding-rows-create_custom_localizationmanager_class-cs
        class CustomLocalizationManager : LocalizationManager
        {
            public override string GetStringOverride(string key)
            {
                switch (key)
                {
                    case "GridViewAlwaysVisibleNewRow":
                        return "Custom Text";
                }
                return base.GetStringOverride(key);

            }
        }
        // << radgridview-rows-adding-rows-create_custom_localizationmanager_class-cs
        public class MainWindow
        {
            // >> radgridview-rows-adding-rows-apply_the_custom_localizationmanager_for_your_application-cs
            public MainWindow()
            {
                InitializeComponent();
                LocalizationManager.Manager = new CustomLocalizationManager();
            }
            // << radgridview-rows-adding-rows-apply_the_custom_localizationmanager_for_your_application-cs

            public void InitializeComponent()
            {
            }
        }
    }
}