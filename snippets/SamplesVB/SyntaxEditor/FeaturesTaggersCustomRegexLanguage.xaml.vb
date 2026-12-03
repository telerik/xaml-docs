Imports System.Collections.Generic
Imports System.Linq
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.SyntaxEditor.Taggers
Imports Telerik.Windows.Controls.SyntaxEditor.UI
Imports Telerik.Windows.SyntaxEditor.Core.Editor
Imports Telerik.Windows.SyntaxEditor.Core.Tagging
Imports Telerik.Windows.SyntaxEditor.Core.Text
Imports WpfApplication.SamplesCS.SyntaxEditor.FeaturesTaggersCustomRegexLanguage

Namespace WpfApplication.SamplesCS.SyntaxEditor
    Public Partial Class FeaturesTaggersCustomRegexLanguage
        Inherits Window
        Private syntaxEditor As RadSyntaxEditor
        Private foldingTagger As BracketFoldingTagger
        Public Sub New()
            Me.InitializeComponent()
            ' >> radsyntaxeditor-features-taggers-custom-regex-language-block_3-vb
            Dim jsonTagger As JsonTagger = New JsonTagger(syntaxEditor)
            syntaxEditor.TaggersRegistry.RegisterTagger(jsonTagger)

            syntaxEditor.TextFormatDefinitions.AddLast(JsonTypes.Key, New TextFormatDefinition(New SolidColorBrush(Colors.DarkSlateBlue)))

            syntaxEditor.TextFormatDefinitions.AddLast(JsonTypes.StringLiteral, New TextFormatDefinition(New SolidColorBrush(Colors.DarkRed)))

            syntaxEditor.TextFormatDefinitions.AddLast(JsonTypes.Number, New TextFormatDefinition(New SolidColorBrush(Colors.DarkGreen)))

            syntaxEditor.TextFormatDefinitions.AddLast(JsonTypes.TrueFalseNull, New TextFormatDefinition(New SolidColorBrush(Colors.DarkBlue)))

            foldingTagger = New BracketFoldingTagger(syntaxEditor)
            syntaxEditor.TaggersRegistry.RegisterTagger(foldingTagger)
            ' << radsyntaxeditor-features-taggers-custom-regex-language-block_3-vb
        End Sub

        ' >> radsyntaxeditor-features-taggers-custom-regex-language-block_1-vb
        Public NotInheritable Class JsonTypes




            Private Shared _Key As Telerik.Windows.SyntaxEditor.Core.Tagging.ClassificationType, _Number As Telerik.Windows.SyntaxEditor.Core.Tagging.ClassificationType, _TrueFalseNull As Telerik.Windows.SyntaxEditor.Core.Tagging.ClassificationType, _StringLiteral As Telerik.Windows.SyntaxEditor.Core.Tagging.ClassificationType
            Shared Sub New()
                Key = New ClassificationType("Key")
                Number = New ClassificationType("Number")
                TrueFalseNull = New ClassificationType("TrueFalseNull")
                StringLiteral = New ClassificationType("StringLiteral")
            End Sub

            Public Shared Property Key As ClassificationType
                Get
                    Return _Key
                End Get
                Private Set(value As ClassificationType)
                    _Key = value
                End Set
            End Property

            Public Shared Property Number As ClassificationType
                Get
                    Return _Number
                End Get
                Private Set(value As ClassificationType)
                    _Number = value
                End Set
            End Property

            Public Shared Property TrueFalseNull As ClassificationType
                Get
                    Return _TrueFalseNull
                End Get
                Private Set(value As ClassificationType)
                    _TrueFalseNull = value
                End Set
            End Property

            Public Shared Property StringLiteral As ClassificationType
                Get
                    Return _StringLiteral
                End Get
                Private Set(value As ClassificationType)
                    _StringLiteral = value
                End Set
            End Property
        End Class
        ' << radsyntaxeditor-features-taggers-custom-regex-language-block_1-vb
    End Class
    ' >> radsyntaxeditor-features-taggers-custom-regex-language-block_2-vb
    Public Class JsonTagger
        Inherits TaggerBase(Of ClassificationTag)
        Public Sub New(editor As ITextDocumentEditor)
            MyBase.New(editor)
        End Sub

        Public Overrides Iterator Function GetTags(spans As NormalizedSnapshotSpanCollection) As IEnumerable(Of TagSpan(Of ClassificationTag))
            Dim regexGroups = New String() {"key", "stringLiteral", "number", "TFN"}

            For Each span In spans
                Dim spanText As String = span.GetText()
                Dim stringToMatch As String = PrepareRegexString()

                Dim regularExpression As Regex = New Regex(stringToMatch, RegexOptions.IgnoreCase Or RegexOptions.ExplicitCapture)
                Dim matches = regularExpression.Matches(spanText)

                For Each match As Match In matches
                    For Each groupName In regexGroups
                        If match.Groups(groupName).Success Then
                            Dim start = span.Start + match.Index
                            Dim tagSpan = CreateTagSpan(Document.CurrentSnapshot, start, match.Length, groupName)

                            Yield tagSpan
                        End If
                    Next
                Next
            Next

            Return
        End Function

        Private Shared Function PrepareRegexString() As String
            Dim keys = "(?<key>\s\*""([^\\""\n]|\\.)\*""?\s\*)(?=:)"
            Dim stringLiterals = "(?<stringLiteral>(?<=:)\s\*""([^\\""\n]|\\.)\*""?\s\*)"
            Dim numbers = "(?<number>(-?)(0|([1-9][0-9]\*))(\\.[0-9]+)?)"
            Dim trueFalseNulls = "(?<TFN>(true|false|null))"

            Dim xamlClassifications = New String() {numbers, trueFalseNulls, stringLiterals, keys}

            Dim builder As StringBuilder = New StringBuilder()

            builder.Append("\s\*")
            For i = 0 To xamlClassifications.Count() - 1 - 1
                builder.AppendFormat("{0}|", xamlClassifications(i))
            Next
            builder.AppendFormat("{0}", xamlClassifications(xamlClassifications.Count() - 1))
            builder.Append("\s\*")

            Return builder.ToString()
        End Function

        Private Shared Function CreateTagSpan(snapshot As TextSnapshot, start As Integer, len As Integer, groupName As String) As TagSpan(Of ClassificationTag)
            Dim textSnapshotSpan = New TextSnapshotSpan(snapshot, New Span(start, len))
            Dim classificationType = GetJsonClassificationType(groupName)
            Dim classificationTag = New ClassificationTag(classificationType)
            Dim tagSpan = New TagSpan(Of ClassificationTag)(textSnapshotSpan, classificationTag)

            Return tagSpan
        End Function

        Private Shared Function GetJsonClassificationType(typestring As String) As ClassificationType
            If Equals(typestring, "key") Then
                Return JsonTypes.Key
            ElseIf Equals(typestring, "stringLiteral") Then
                Return JsonTypes.StringLiteral
            ElseIf Equals(typestring, "number") Then
                Return JsonTypes.Number
            ElseIf Equals(typestring, "TFN") Then
                Return JsonTypes.TrueFalseNull
            End If

            Return Nothing
        End Function
    End Class
    ' << radsyntaxeditor-features-taggers-custom-regex-language-block_2-vb

End Namespace
