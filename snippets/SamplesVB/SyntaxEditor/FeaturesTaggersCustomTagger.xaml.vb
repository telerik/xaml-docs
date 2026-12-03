Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.SyntaxEditor.Core.Tagging
Imports Telerik.Windows.SyntaxEditor.Core.Editor
Imports System.Collections.Generic
Imports Telerik.Windows.SyntaxEditor.Core.Text

Namespace WpfApplication.SamplesCS.SyntaxEditor
    Public Partial Class FeaturesTaggersCustomTagger
        Inherits Window
        Private syntaxEditor As RadSyntaxEditor
        Private simpleToolTipTaggerField As SimpleToolTipTagger
        Public Sub New()
            Me.InitializeComponent()
            ' >> radsyntaxeditor-features-taggers-custom-tagger-block_2-vb

            Dim simpleToolTipTagger = New SimpleToolTipTagger(syntaxEditor)
            If Not syntaxEditor.TaggersRegistry.IsTaggerRegistered(simpleToolTipTagger) Then
                syntaxEditor.TaggersRegistry.RegisterTagger(simpleToolTipTaggerField)
            End If
            simpleToolTipTagger.UpdateSearchWord("Telerik")
            ' << radsyntaxeditor-features-taggers-custom-tagger-block_2-vb
        End Sub

        ' >> radsyntaxeditor-features-taggers-custom-tagger-block_1-vb

        Public Class SimpleToolTipTagger
            Inherits TaggerBase(Of ToolTipTag)
            Private searchWord As String

            Public Sub New(editor As ITextDocumentEditor)
                MyBase.New(editor)
            End Sub

            Public Overrides Iterator Function GetTags(spans As NormalizedSnapshotSpanCollection) As IEnumerable(Of TagSpan(Of ToolTipTag))
                If String.IsNullOrEmpty(searchWord) Then
                    Return
                End If

                Dim snapshot = Document.CurrentSnapshot
                For Each snapshotSpan In spans
                    Dim lineString As String = snapshotSpan.GetText()
                    Dim index = lineString.IndexOf(searchWord)
                    While index <> -1
                        Dim tempSnapshotSpan As TextSnapshotSpan = New TextSnapshotSpan(snapshot, New Span(snapshotSpan.Start + index, searchWord.Length))

                        Yield New TagSpan(Of ToolTipTag)(tempSnapshotSpan, New ToolTipTag("Sample tooltip " & searchWord))

                        index = lineString.IndexOf(searchWord, index + searchWord.Length)
                    End While
                Next
            End Function

            Public Sub UpdateSearchWord(newSearchWord As String)
                searchWord = newSearchWord
                CallOnTagsChanged(Document.CurrentSnapshot.Span)
            End Sub
        End Class
        ' << radsyntaxeditor-features-taggers-custom-tagger-block_1-vb



    End Class
End Namespace
