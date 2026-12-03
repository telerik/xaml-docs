Imports System
Imports System.Windows
Imports System.Windows.Media.Imaging
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.SyntaxEditor.UI.IntelliPrompt.Completion
Imports Telerik.Windows.Controls.SyntaxEditor.UI.IntelliPrompt.Overloading

Namespace WpfApplication.SamplesCS.SyntaxEditor
    Public Partial Class FeaturesIntelliprompts
        Inherits Window
        Private syntaxEditor As RadSyntaxEditor
        Public Sub New()
            Me.InitializeComponent()
            ' >> radsyntaxeditor-features-intelliprompts-block_1-vb

            Dim completionListItems = New CompletionInfoCollection() From {
    New CompletionInfo("Collapsed", New BitmapImage(New Uri("../../Icons/Entity-Enum.png", UriKind.RelativeOrAbsolute))),
    New CompletionInfo("Hidden", New BitmapImage(New Uri("../../Icons/Entity-Enum.png", UriKind.RelativeOrAbsolute))),
    New CompletionInfo("Visible", New BitmapImage(New Uri("../../Icons/Entity-Enum.png", UriKind.RelativeOrAbsolute)))
}

            syntaxEditor.IntelliPrompts.CompletionListWindow.Presenter.CompletionListItems = completionListItems
            syntaxEditor.CompleteCode() ' or this.syntaxEditor.IntelliPrompts.CompletionListWindow.Show();
            ' << radsyntaxeditor-features-intelliprompts-block_1-vb

            ' >> radsyntaxeditor-features-intelliprompts-block_2-vb

            Dim overloadList = New OverloadInfoCollection From {
    New OverloadInfo("Span? RadSyntaxEditor.Find(string searchText, int startIndex)", "Finds the specified searchText."),
    New OverloadInfo("Span? RadSyntaxEditor.Find(string searchText, int startIndex, bool useRegularExpression)", "Finds the specified searchText.")
}

            syntaxEditor.IntelliPrompts.OverloadListWindow.Presenter.OverloadListItems = overloadList
            syntaxEditor.IntelliPrompts.OverloadListWindow.Show()
            ' << radsyntaxeditor-features-intelliprompts-block_2-vb
        End Sub



    End Class
End Namespace
