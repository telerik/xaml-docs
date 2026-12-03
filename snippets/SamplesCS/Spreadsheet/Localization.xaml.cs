using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Spreadsheet;
using System.Windows;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public static class RadSpreadsheetResources
    {
        public static System.Resources.ResourceManager ResourceManager { get; } = null;
        public static string Spreadsheet_Workbook { get; } = string.Empty;
    }

    public partial class Localization : Window
    {
        public Localization()
        {
            this.InitializeComponent();
        }

        private void Block1Method()
        {
            // >> radspreadsheet-localization-block_1-cs
            LocalizationManager.Manager = new LocalizationManager()
            {
                ResourceManager = RadSpreadsheetResources.ResourceManager
            };
            // << radspreadsheet-localization-block_1-cs
        }

        private void Block2Method()
        {
            // >> radspreadsheet-localization-block_2-cs
            LocalizationManager.Manager = new CustomLocalizationManager();
            // << radspreadsheet-localization-block_2-cs
        }

        // >> radspreadsheet-localization-block_3-cs
        public class CustomLocalizationManager : LocalizationManager
        {
            public override string GetStringOverride(string key)
            {
                switch (key)
                {
                    //----------------------
                    case "Spreadsheet_Workbook":
                        return RadSpreadsheetResources.Spreadsheet_Workbook;
                        //----------------------
                }
                return base.GetStringOverride(key);
            }
        }
        // << radspreadsheet-localization-block_3-cs

        public class CustomLocalizationManager2 : LocalizationManager
        {
            // >> radspreadsheet-localization-block_4-cs
            public override string GetStringOverride(string key)
            {
                switch (key)
                {
                    case "Ok":
                        return "~Ok~";
                    case "Cancel":
                        return "~Cancel~";

                        //Insert any other keys that you need.
                }
                return base.GetStringOverride(key);
            }
            // << radspreadsheet-localization-block_4-cs
        }

    }
}