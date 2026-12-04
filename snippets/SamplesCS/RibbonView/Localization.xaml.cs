using Telerik.Windows.Controls;
using System.Windows;
using System.Resources;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class Localization : Window
    {
        public Localization()
        {
            this.InitializeComponent();
            // >> radribbonview-localization-block_1-cs
            LocalizationManager.Manager = new LocalizationManager()
            {
                ResourceManager = RibbonResources.ResourceManager
            };
            // << radribbonview-localization-block_1-cs
        }

        public class CustomLocalizationManager2 : LocalizationManager
        {
            // >> radribbonview-localization-block_5-cs
            public override string GetStringOverride(string key)
            {
                switch (key)
                {
                    case "RibbonViewQATMinimize":
                        return RibbonBarResources.RibbonBarQATMinimize;
                }
                return base.GetStringOverride(key);
            }
            // << radribbonview-localization-block_5-cs
        }
        // >> radribbonview-localization-block_3-cs
        public class CustomLocalizationManager : LocalizationManager
        {
            public override string GetStringOverride(string key)
            {
                switch (key)
                {
                    case "RibbonViewQATMinimize":
                        return "Minimieren der Multifunktionsleiste";
                    case "RibbonViewQATCustomize":
                        return "Anpassen Sie die Symbolleiste";
                    case "RibbonViewQATShowBelow":
                        return "Zeigen unten die Multifunktionsleiste";
                }
                return base.GetStringOverride(key);
            }
        }
        // << radribbonview-localization-block_3-cs
        private class RibbonBarResources
        {
            public static string RibbonBarQATMinimize { get; internal set; }
        }
        private class RibbonResources
        {
            public static ResourceManager ResourceManager { get; internal set; }
        }

    }
}