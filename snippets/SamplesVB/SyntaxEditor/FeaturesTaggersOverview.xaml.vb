Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.SyntaxEditor.Tagging.Taggers

Namespace WpfApplication.SamplesCS.SyntaxEditor
    Public Partial Class FeaturesTaggersOverview
        Inherits Window
        Public Property syntaxEditor As RadSyntaxEditor
        Private cSharpTagger As CSharpTagger
        Public Sub New()
            Me.InitializeComponent()
            ' >> radsyntaxeditor-features-taggers-overview-block_1-vb

            Dim cSharpTagger = New CSharpTagger(syntaxEditor)
            If Not syntaxEditor.TaggersRegistry.IsTaggerRegistered(cSharpTagger) Then
                syntaxEditor.TaggersRegistry.RegisterTagger(Me.cSharpTagger)
            End If

            Dim textSearchTagger = New TextSearchHighlightTagger(syntaxEditor, TextSearchHighlightTagger.SearchFormatDefinition)
            If Not syntaxEditor.TaggersRegistry.IsTaggerRegistered(textSearchTagger) Then
                syntaxEditor.TaggersRegistry.RegisterTagger(textSearchTagger)
            End If
            ' << radsyntaxeditor-features-taggers-overview-block_1-vb
        End Sub



    End Class
End Namespace
