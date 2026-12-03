using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ScheduleView;
using System.Resources;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class Localization : Window
    {
        public Localization()
        {
            this.InitializeComponent();
        }

        private void ConfigureLocalization()
        {
            // >> radscheduleview-localization-block_1-cs
            LocalizationManager.Manager = new CustomLocalizationManager();
            // << radscheduleview-localization-block_1-cs

            // >> radscheduleview-localization-block_3-cs
            LocalizationManager.Manager = new LocalizationManager()
            {
                ResourceManager = ScheduleViewResources.ResourceManager
            };
            // << radscheduleview-localization-block_3-cs
        }

        // >> radscheduleview-localization-block_5-cs
        public class CustomLocalizationManager : ScheduleViewLocalizationManager
        {
            public override string GetStringOverride(string key)
            {
                switch (key)
                {
                    case "Timeline":
                        return "Zeitline";
                    case "Day":
                        return "Tag";
                    case "Week":
                        return "Woche";
                    case "Month":
                        return "Monat";
                    case "SaveAndCloseCommandText":
                        return "Speichern & Sliessen";
                    case "EditRecurrence":
                        return "Serie bearbeithen";
                    case "Categories":
                        return "Kategrisieren";
                }
                return base.GetStringOverride(key);
            }
        }
        // << radscheduleview-localization-block_5-cs

        public class AnotherCustomLocalizationManager : ScheduleViewLocalizationManager
        {
            // >> radscheduleview-localization-block_7-cs
            public override string GetStringOverride(string key)
            {
                switch (key)
                {
                    //----------------------
                    case "Timeline":
                        return ScheduleViewResources.Timeline;
                        //----------------------
                }
                return base.GetStringOverride(key);
            }
            // << radscheduleview-localization-block_7-cs
        }

        // >> radscheduleview-localization-block_9-cs
        public partial class App : Application
        {
            public App()
            {
                System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("nl");
                System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("nl");
            }
        }
        // << radscheduleview-localization-block_9-cs

    }
    class ScheduleViewResources
    {
        public static ResourceManager ResourceManager { get; internal set; }
        public static string Timeline { get; internal set; }
    }
}