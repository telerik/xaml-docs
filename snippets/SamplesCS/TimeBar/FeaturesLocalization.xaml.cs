using System.Globalization;
using System.Resources;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.TimeBar
{
    public partial class FeaturesLocalization : Window
    {
        public FeaturesLocalization()
        {
            this.InitializeComponent();

            // >> radtimebar-features-localization-block_7-cs
            LocalizationManager.Manager = new CustomLocalizationManager();
            // << radtimebar-features-localization-block_7-cs

            // >> radtimebar-features-localization-block_1-cs
            LocalizationManager.Manager = new LocalizationManager()
            {
                ResourceManager = RadTimeBarResource.ResourceManager
            };
            // << radtimebar-features-localization-block_1-cs

            // >> radtimebar-features-localization-block_3-cs
            CultureInfo culture = new CultureInfo("de");
            System.Threading.Thread.CurrentThread.CurrentCulture = culture;
            System.Threading.Thread.CurrentThread.CurrentUICulture = culture;
            // << radtimebar-features-localization-block_3-cs
        }





        // >> radtimebar-features-localization-block_5-cs
        public class CustomLocalizationManager : LocalizationManager
        {
            public override string GetStringOverride(string key)
            {
                switch (key)
                {
                    case "Day":
                        return "Tag";
                    case "Week":
                        return "Woche";
                    case "Month":
                        return "Monat";
                    case "Quarter":
                        return "Quartal";
                }
                return base.GetStringOverride(key);
            }
        }
        // << radtimebar-features-localization-block_5-cs



        // >> radtimebar-features-localization-block_9-cs
        public void App()
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("de");
            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("de");
            InitializeComponent();
        }
        // << radtimebar-features-localization-block_9-cs

    }

    public class RadTimeBarResource
    {
        public static ResourceManager ResourceManager { get; internal set; }
    }
}