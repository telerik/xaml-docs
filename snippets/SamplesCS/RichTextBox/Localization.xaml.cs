using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class Localization : Window
    {
        public Localization()
        {
            this.InitializeComponent();
        }

        private void ConfigureLocalization()
        {
        // >> radrichtextbox-localization-block_1-cs
        LocalizationManager.Manager = new LocalizationManager()
        {
            ResourceManager = RadRichTextBoxResources.ResourceManager
    
        };
        // << radrichtextbox-localization-block_1-cs

        // >> radrichtextbox-localization-block_2-cs
        LocalizationManager.Manager = new CustomLocalizationManager();
        // << radrichtextbox-localization-block_2-cs
        }

        // >> radrichtextbox-localization-block_3-cs
        public class CustomLocalizationManager : LocalizationManager
        {
            public override string GetStringOverride(string key)
            {
                switch (key)
                {
                    case "Documents_FindReplaceDialog_FindNext":
                        return "Weitersuchen";
                    case "Documents_FindReplaceDialog_Header":
                        return "Suchen und Ersetzen";
                    case "Documents_FindReplaceDialog_Replace":
                        return "Ersetzen";
                    case "Documents_FindReplaceDialog_ReplaceAll":
                        return "Alle ersetzen";
                    case "Documents_FindReplaceDialog_ReplaceWith":
                        return "Ersetzen durch";
                    case "Documents_FindReplaceDialog_TextToFind":
                        return "Suchen nach";
                    case "Documents_FindReplaceDialog_RestartSearch":
                        return "Zeigen unten die Multifunktionsleiste";
                    case "Documents_FindReplaceDialog_SearchedTextNotFound":
                        return "Der Suchbegriff wurde nicht gefunden";
                }
                return base.GetStringOverride(key);
            }
        }
        // << radrichtextbox-localization-block_3-cs

        public class ResourceLocalizationManager : LocalizationManager
        {
        // >> radrichtextbox-localization-block_4-cs
        public override string GetStringOverride(string key)
        {
            switch (key)
            {
                //----------------------
                case "Documents_FindReplaceDialog_TextToFind":
                    return MyRadRichTextBoxResources.Documents_FindReplaceDialog_TextToFind;
                    //----------------------
            }
            return base.GetStringOverride(key);
        }
        // << radrichtextbox-localization-block_4-cs
        }

    }
}