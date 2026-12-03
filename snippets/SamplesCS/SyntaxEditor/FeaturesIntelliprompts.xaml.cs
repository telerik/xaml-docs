using System;
using System.Windows;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.SyntaxEditor.UI.IntelliPrompt.Completion;
using Telerik.Windows.Controls.SyntaxEditor.UI.IntelliPrompt.Overloading;

namespace WpfApplication.SamplesCS.SyntaxEditor
{
    public partial class FeaturesIntelliprompts : Window
    {
        RadSyntaxEditor syntaxEditor;
        public FeaturesIntelliprompts()
        {
            this.InitializeComponent();
            // >> radsyntaxeditor-features-intelliprompts-block_1-cs

            var completionListItems = new CompletionInfoCollection()
    {
        new CompletionInfo("Collapsed", new BitmapImage(new Uri("../../Icons/Entity-Enum.png", UriKind.RelativeOrAbsolute))),
        new CompletionInfo("Hidden", new BitmapImage(new Uri("../../Icons/Entity-Enum.png", UriKind.RelativeOrAbsolute))),
        new CompletionInfo("Visible", new BitmapImage(new Uri("../../Icons/Entity-Enum.png", UriKind.RelativeOrAbsolute))),
    };

            this.syntaxEditor.IntelliPrompts.CompletionListWindow.Presenter.CompletionListItems = completionListItems;
            this.syntaxEditor.CompleteCode(); // or this.syntaxEditor.IntelliPrompts.CompletionListWindow.Show();
                                              // << radsyntaxeditor-features-intelliprompts-block_1-cs

            // >> radsyntaxeditor-features-intelliprompts-block_2-cs

            var overloadList = new OverloadInfoCollection
    {
        new OverloadInfo("Span? RadSyntaxEditor.Find(string searchText, int startIndex)", "Finds the specified searchText."),
        new OverloadInfo("Span? RadSyntaxEditor.Find(string searchText, int startIndex, bool useRegularExpression)", "Finds the specified searchText.")
    };

            this.syntaxEditor.IntelliPrompts.OverloadListWindow.Presenter.OverloadListItems = overloadList;
            this.syntaxEditor.IntelliPrompts.OverloadListWindow.Show();
            // << radsyntaxeditor-features-intelliprompts-block_2-cs
        }



    }
}