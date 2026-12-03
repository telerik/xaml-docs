using Telerik.Windows.Controls;
using System.Windows;
using System.Resources;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class Localization : Window
    {
        public Localization()
        {
            this.InitializeComponent();

            // >> raddiagram-localization-block_1-cs
            LocalizationManager.Manager = new LocalizationManager()
            {
                ResourceManager = DiagramResources.ResourceManager
            };
            // << raddiagram-localization-block_1-cs
        }


        // >> raddiagram-localization-block_3-cs
        public class CustomLocalizationManager : LocalizationManager
        {
            public override string GetStringOverride(string key)
            {
                switch (key)
                {
                    case "Diagram_Rotate":
                        return "Rotate";
                    case "Auto_fit":
                        return "Auto Fit";
                    //SettingsPane parts localization strings
                    case "SettingsPane_SizeTab":
                        return "Size";
                    case "SettingsPane_HomeTab":
                        return "Home";
                    case "SettingsPane_Copy":
                        return "Copy";
                    case "SettingsPane_Cut":
                        return "Cut";
                    case "SettingsPane_Paste":
                        return "Paste";
                    case "SettingsPane_Delete":
                        return "Delete";
                }
                return base.GetStringOverride(key);
            }
        }
        // << raddiagram-localization-block_3-cs
        public class CustomLocalizationManager2 : LocalizationManager
        {
            // >> raddiagram-localization-block_4-cs
            public override string GetStringOverride(string key)
            {
                switch (key)
                {
                    //----------------------
                    case "Diagram_Rotate":
                        return DiagramResources.Diagram_Rotate;
                        //----------------------
                }
                return base.GetStringOverride(key);
            }
            // << raddiagram-localization-block_4-cs
        }
        private class DiagramResources
        {
            public static string Diagram_Rotate { get; internal set; }
            public static ResourceManager ResourceManager { get; internal set; }
        }
    }
}