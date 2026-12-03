Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.SyntaxEditor.UI
Imports Telerik.Windows.SyntaxEditor.Core.Tagging

Namespace WpfApplication.SamplesCS.SyntaxEditor
    Public Partial Class FeaturesTaggersWordTaggers
        Inherits Window
        Private syntaxEditor As RadSyntaxEditor = New RadSyntaxEditor()
        Public Sub New()
            Me.InitializeComponent()
            ' >> radsyntaxeditor-features-taggers-word-taggers-block_1-vb
            syntaxEditor.TextFormatDefinitions.AddLast(ClassificationTypes.Keyword, New TextFormatDefinition(New SolidColorBrush(Colors.Red), FontWeights.Bold, CSharpImpl.__Assign(FontStyle, FontStyles.Italic)))
            ' << radsyntaxeditor-features-taggers-word-taggers-block_1-vb
        End Sub

        Private Class CSharpImpl
            <Obsolete("Please refactor calling code to use normal Visual Basic assignment")>
            Shared Function __Assign(Of T)(ByRef target As T, value As T) As T
                target = value
                Return value
            End Function
        End Class



    End Class
End Namespace
