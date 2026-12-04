Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.SyntaxEditor.Taggers
Imports Telerik.Windows.SyntaxEditor.Core.Editor

Namespace WpfApplication.SamplesCS.SyntaxEditor
    Public Partial Class FeaturesTaggersFoldingTaggers
        Inherits Window
        Private foldingTagger As CSharpFoldingTagger
        Private syntaxEditor As RadSyntaxEditor
        Public Sub New()
            Me.InitializeComponent()
            ' >> radsyntaxeditor-features-taggers-folding-taggers-block_1-vb
            foldingTagger = New CSharpFoldingTagger(syntaxEditor)
            syntaxEditor.TaggersRegistry.RegisterTagger(foldingTagger)
            ' << radsyntaxeditor-features-taggers-folding-taggers-block_1-vb
        End Sub







    End Class
    Friend Class CustomFoldingTagger
        Inherits CSharpFoldingTagger
        ' >> radsyntaxeditor-features-taggers-folding-taggers-block_2-vb
        Public Sub New(editor As ITextDocumentEditor)
            MyBase.New(editor)
            FoldingRegionDefinitions.Add(New FoldingRegionDefinition("FUNCTION", "END"))
            FoldingRegionDefinitions.Add(New FoldingRegionDefinition("IF", "END IF"))
        End Sub
        ' << radsyntaxeditor-features-taggers-folding-taggers-block_2-vb

        ' >> radsyntaxeditor-features-taggers-folding-taggers-block_3-vb
        Protected Overrides Function BuildStartRegionBlockPattern(startToEndMap As Dictionary(Of String, String)) As String
            ' returns \bFUNCTION\b|\bIF\b
            Return String.Join("|", startToEndMap.Keys.Select(Function(x) String.Format("\b{0}\b", x)))
        End Function

        Protected Overrides Function BuildEndRegionBlockPattern(startToEndMap As Dictionary(Of String, String)) As String
            ' returns \bEND\b|\bEND IF\b
            Return String.Join("|", startToEndMap.Values.Select(Function(x) String.Format("\b{0}\b", x)))
        End Function
        ' << radsyntaxeditor-features-taggers-folding-taggers-block_3-vb
    End Class
End Namespace
