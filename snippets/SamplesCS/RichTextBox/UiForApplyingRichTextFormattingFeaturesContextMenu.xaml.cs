using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using Telerik.Windows;
using Telerik.Windows.Controls.RichTextBoxUI.Menus;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class UiForApplyingRichTextFormattingFeaturesContextMenu : Window
    {
        public UiForApplyingRichTextFormattingFeaturesContextMenu()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void SubscribeToContextMenu()
        {
        // >> radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_2-cs

        Telerik.Windows.Controls.RichTextBoxUI.ContextMenu contextMenu = (Telerik.Windows.Controls.RichTextBoxUI.ContextMenu)this.radRichTextBox.ContextMenu;
        contextMenu.Showing += RichTextBox_ContextMenuShowing;
// << radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_2-cs
        }

// >> radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_3-cs
	private void RichTextBox_ContextMenuShowing(object sender, Telerik.Windows.Controls.RichTextBoxUI.Menus.ContextMenuEventArgs e)
        {
            if (!this.radRichTextBox.Document.Selection.IsEmpty)
            {
                RadMenuItem menuItem = new RadMenuItem()
                {
                    Header = "Change selection foreground"
                };
                menuItem.Click += this.OnChangeSelectionForeground;

                ContextMenuGroup contextMenuGroup = new ContextMenuGroup();
                contextMenuGroup.Add(menuItem);
                e.ContextMenuGroupCollection.Add(contextMenuGroup);
            }
        }

        private void OnChangeSelectionForeground(object sender, RadRoutedEventArgs e)
        {
            this.radRichTextBox.ChangeTextForeColor(Colors.Red);
        }
        // << radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_3-cs

        // >> radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_4-cs
        public class CustomContextMenuBuilder : ContextMenuContentBuilder
        {
            public override ContextMenuGroupCollection Construct()
            {
                var groupsCollection = base.Construct();
                if (!this.RadRichTextBox.Document.Selection.IsEmpty)
                {
                    RadMenuItem menuItem = new RadMenuItem()
                    {
                        Header = "Change selection foreground"
                    };
                    menuItem.Click += this.OnChangeSelectionForeground;

                    ContextMenuGroup contextMenuGroup = new ContextMenuGroup();
                    contextMenuGroup.Add(menuItem);
                    groupsCollection.Add(contextMenuGroup);
                }
                return groupsCollection;
            }

            private void OnChangeSelectionForeground(object sender, RadRoutedEventArgs e)
            {
                this.RadRichTextBox.ChangeTextForeColor(Colors.Red);
            }
        }
        // << radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_4-cs

        private void SetContextMenuBuilder()
        {
        // >> radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_5-cs
        Telerik.Windows.Controls.RichTextBoxUI.ContextMenu contextMenu = (Telerik.Windows.Controls.RichTextBoxUI.ContextMenu)this.radRichTextBox.ContextMenu;
        contextMenu.ContentBuilder = new CustomContextMenuBuilder();
// << radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_5-cs
        }

        private void CreateContextMenu()
        {
// >> radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_6-cs
      
    this.radRichTextBox.ContextMenu = new Telerik.Windows.Controls.RichTextBoxUI.ContextMenu();
    Telerik.Windows.Controls.RichTextBoxUI.ContextMenu contextMenu = (Telerik.Windows.Controls.RichTextBoxUI.ContextMenu)this.radRichTextBox.ContextMenu;
        contextMenu.ContentBuilder = new CustomContextMenuBuilder();
        // << radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_6-cs
        }

    }
}