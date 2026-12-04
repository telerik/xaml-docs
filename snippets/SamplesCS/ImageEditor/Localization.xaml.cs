using Telerik.Windows.Controls;
using System.Windows;
using System.Resources;

namespace WpfApplication.SamplesCS.ImageEditor
{
    public partial class Localization : Window
    {
        public Localization()
        {
            this.InitializeComponent();
            // >> radimageeditor-localization-create_localizationmanager-cs
            LocalizationManager.Manager = new LocalizationManager()
            {
                ResourceManager = MyRadImageEditorResources.ResourceManager
            };
            // << radimageeditor-localization-create_localizationmanager-cs

            // >> radimageeditor-localization-create_custom_localizationmanager-cs
            LocalizationManager.Manager = new CustomLocalizationManager();
            // << radimageeditor-localization-create_custom_localizationmanager-cs
        }



        // >> radimageeditor-localization-localize_strings-cs
        public class CustomLocalizationManager : LocalizationManager
        {
            public override string GetStringOverride(string key)
            {
                switch (key)
                {
                    case "ImageEditor_Resize":
                        return "New Resize";
                    case "ImageEditor_CanvasResize":
                        return "New Canvas Resize";
                    case "ImageEditor_Rotate90":
                        return "New Rotate at 90";
                    case "ImageEditor_Rotate180":
                        return "New Rotate at 180";
                    case "ImageEditor_Rotate270":
                        return "New Rotate at 270";
                    case "ImageEditor_RoundCorners":
                        return "New Round Corners";
                    case "ImageEditor_FlipHorizontal":
                        return "New Flip Horizontal";
                    case "ImageEditor_FlipVertical":
                        return "New Flip Vertical";
                    case "ImageEditor_Crop":
                        return "New Crop";
                        //...
                }
                return base.GetStringOverride(key);
            }
        }
        // << radimageeditor-localization-localize_strings-cs
        public class CustomLocalizationManager2 : LocalizationManager
        {
            // >> radimageeditor-localization-localization_using_resource_files-cs
            public override string GetStringOverride(string key)
            {
                switch (key)
                {
                    //----------------------
                    case "ImageEditor_Resize":
                        return MyRadImageEditorResources.ImageEditor_Resize;
                        //----------------------
                }

                return base.GetStringOverride(key);
            }
            // << radimageeditor-localization-localization_using_resource_files-cs
        }
    }
    class MyRadImageEditorResources
    {
        public static string ImageEditor_Resize { get; internal set; }
        public static ResourceManager ResourceManager { get; internal set; }
    }
}