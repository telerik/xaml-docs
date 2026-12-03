using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.SpellChecker
{
    public static class RadSpellCheckerResources
    {
        public static System.Resources.ResourceManager ResourceManager { get; } = new System.Resources.ResourceManager(typeof(RadSpellCheckerResources));
    }

    public static class MyRadSpellcheckerResources
    {
        public static string Documents_SpellCheckingDialog_Header { get; } = "Header";
    }

    public partial class Localization : Window
    {
        public Localization()
        {
            this.InitializeComponent();
        }

        private void Block1Method()
        {
            // >> radspellchecker-localization-block_1-cs
            LocalizationManager.Manager = new LocalizationManager()
            {
                ResourceManager = RadSpellCheckerResources.ResourceManager
            };
            // << radspellchecker-localization-block_1-cs
        }

        private void Block3Method()
        {
            // >> radspellchecker-localization-block_3-cs
            LocalizationManager.Manager = new CustomLocalizationManager();
            // << radspellchecker-localization-block_3-cs
        }

        // >> radspellchecker-localization-block_4-cs
        public class CustomLocalizationManager : LocalizationManager
        {
            public override string GetStringOverride(string key)
            {
                switch (key)
                {
                    case "Documents_SpellCheckingDialog_Header":
                        return "New Header";
                    case "Documents_SpellCheckingDialog_NotInDictionary":
                        return "New NotInDictionary Notification";
                    case "Documents_SpellCheckingDialog_IgnoreAll":
                        return "New Ignore All";
                    case "Documents_SpellCheckingDialog_AddToDictionary":
                        return "New Add to Dictionary";
                    case "Documents_SpellCheckingDialog_ChangeTo":
                        return "New Change to";
                    case "Documents_SpellCheckingDialog_Change":
                        return "New Change";
                    case "Documents_SpellCheckingDialog_Suggestions":
                        return "New Suggestions";
                    case "Documents_SpellCheckingDialog_EditCustomDictionary":
                        return "New Show EditCustomDictionary";
                }
                return base.GetStringOverride(key);
            }
        }
        // << radspellchecker-localization-block_4-cs

        public class CustomLocalizationManager2 : LocalizationManager
        {
            // >> radspellchecker-localization-block_5-cs
            public override string GetStringOverride(string key)
            {
                switch (key)
                {
                    //----------------------
                    case "Documents_SpellCheckingDialog_Header":
                        return MyRadSpellcheckerResources.Documents_SpellCheckingDialog_Header;
                        //----------------------
                }
                return base.GetStringOverride(key);
            }
            // << radspellchecker-localization-block_5-cs
        }

    }
}