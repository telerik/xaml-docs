using Telerik.Windows.Controls;
using System.Windows;
using System.Resources;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class Localization : Window
    {
        public Localization()
        {
            this.InitializeComponent();
            // >> radpdfviewer-localization-block_1-cs
            LocalizationManager.Manager = new LocalizationManager()
            {
                ResourceManager = RadPdfViewerResources.ResourceManager
            };
            // << radpdfviewer-localization-block_1-cs
        }


        void Test1()
        {
            // >> radpdfviewer-localization-block_2-cs
            LocalizationManager.Manager = new CustomLocalizationManager();
            // << radpdfviewer-localization-block_2-cs
        }



        // >> radpdfviewer-localization-block_3-cs
        public class CustomLocalizationManager : LocalizationManager
        {
            public override string GetStringOverride(string key)
            {
                switch (key)
                {
                    //----------------------
                    case "BusyIndicatorLoading":
                        return "Loading...";
                    case "FixedDocumentViewers_BeginningOfDocumentReachedMessage":
                        return "You have reached the beginning of the document.";
                    case "FixedDocumentViewers_CaseSensitive":
                        return "Case Sensitive";
                    case "FixedDocumentViewers_EndOfDocumentReachedMessage":
                        return "You have reached the end of the document.";
                    case "FixedDocumentViewers_FindDialogHeader":
                        return "Find";
                    case "FixedDocumentViewers_FindNext":
                        return "Find Next";
                    case "FixedDocumentViewers_FindPrevious":
                        return "Find Previous";
                    case "FixedDocumentViewers_Options":
                        return "Options";
                    case "FixedDocumentViewers_SearchInTheDocument":
                        return "Search in the document...dddddd";
                    case "FixedDocumentViewers_UseRegularExpression":
                        return "Use Regular Expression";
                    case "FixedDocumentViewers_WholeWordsOnly":
                        return "Whole Words Only";
                    case "FixedDocumentViewers_FitWidth":
                        return "Fit Width";
                    case "FixedDocumentViewers_ZoomToPageLevel":
                        return "Zoom to Page Level";
                        //----------------------
                }
                return base.GetStringOverride(key);
            }
        }
        // << radpdfviewer-localization-block_3-cs

        private class RadPdfViewerResources
        {
            public static ResourceManager ResourceManager { get; internal set; }
        }

    }
    // >> radpdfviewer-localization-block_4-cs
    public class CustomLocalizationManager : LocalizationManager
    {
        public override string GetStringOverride(string key)
        {
            switch (key)
            {
                //----------------------
                case "FixedDocumentViewers_BeginningOfDocumentReachedMessage":
                    return MyRadPdfViewerResources.FixedDocumentViewers_BeginningOfDocumentReachedMessage;
                    //----------------------
            }
            return base.GetStringOverride(key);
        }

        private class MyRadPdfViewerResources
        {
            public static string FixedDocumentViewers_BeginningOfDocumentReachedMessage { get; internal set; }
        }
    }
    // << radpdfviewer-localization-block_4-cs
}