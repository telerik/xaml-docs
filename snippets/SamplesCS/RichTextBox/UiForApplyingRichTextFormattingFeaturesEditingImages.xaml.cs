using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls.RichTextBoxUI.Menus;
using Telerik.Windows.Documents.RichTextBoxCommands;
using Telerik.Windows.Documents.UI;
using Telerik.Windows.Documents.UI.Layers;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class UiForApplyingRichTextFormattingFeaturesEditingImages : Window
    {
        public UiForApplyingRichTextFormattingFeaturesEditingImages()
        {
            this.InitializeComponent();
        }

        // >> radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_1-cs
        public class CustomLayersBuilder : UILayersBuilder
        {
            protected override void BuildUILayersOverride(IUILayerContainer uiLayerContainer)
            {
                uiLayerContainer.UILayers.Remove("AdornerLayer");
            }
        }
        // << radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_1-cs

        private void ConfigureImageAdorner()
        {
            // >> radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_2-cs
            this.radRichTextBox.ImageSelectionAdornerSettings.CanDrag = false;
            this.radRichTextBox.ImageSelectionAdornerSettings.CanResize = false;
            this.radRichTextBox.ImageSelectionAdornerSettings.CanRotate = false;
            // << radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_2-cs

            // >> radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_4-cs
            this.radRichTextBox.IsImageMiniToolBarEnabled = false;
            // << radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_4-cs
        }

        // >> radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_5-cs
        public class CustomMenuBuilder : ContextMenuContentBuilder
        {
            private RadRichTextBox radRichTextBox;

            public CustomMenuBuilder(RadRichTextBox radRichTextBox)
                : base()
            {
                this.radRichTextBox = radRichTextBox;
            }

            protected override ContextMenuGroup CreateImageCommands()
            {
                ContextMenuGroup imageCommands = new ContextMenuGroup(ContextMenuGroupType.ImageCommands);
                imageCommands.Add(RadMenuItemFactory.CreateMenuItem(LocalizationManager.GetString("Documents_ContextMenu_Image_InsertCaption"), "16/InsertCaption.png", this.radRichTextBox.Commands.ShowInsertCaptionDialogCommand));

                return imageCommands;
            }
        }

        internal static class RadMenuItemFactory
        {
            private const string BaseImagePath = "/Telerik.Windows.Controls.RichTextBoxUI;component/Images/MSOffice/";

            public static RadMenuItem CreateMenuItem(string text, string relativePath)
            {
                return CreateMenuItem(text, relativePath, null, null);
            }

            public static RadMenuItem CreateMenuItem(string text, string imageRelativePath, RichTextBoxCommandBase command, object commandParameter = null)
            {
                RadMenuItem menuItem = new RadMenuItem();
                menuItem.Header = text;

                if (imageRelativePath != null)
                {
                    menuItem.Icon = new System.Windows.Controls.Image() { Source = new BitmapImage(new Uri(BaseImagePath + imageRelativePath, UriKind.Relative)), Stretch = Stretch.None };
                }

                menuItem.Command = command;

                if (commandParameter != null)
                {
                    menuItem.CommandParameter = commandParameter;
                }

                return menuItem;
            }
        }
        // << radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_5-cs

        private void ConfigureContextMenu()
        {
            // >> radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_6-cs
            Telerik.Windows.Controls.RichTextBoxUI.ContextMenu contextMenu = (Telerik.Windows.Controls.RichTextBoxUI.ContextMenu)this.radRichTextBox.ContextMenu;
            contextMenu.ContentBuilder = new CustomMenuBuilder(this.radRichTextBox);
            // << radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_6-cs
        }

    }
}