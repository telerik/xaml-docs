Imports System.Collections.Generic
Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.SyntaxEditor.Tagging.Taggers
Imports Telerik.Windows.Controls.SyntaxEditor.UI
Imports Telerik.Windows.SyntaxEditor.Core.Tagging
Imports System.Runtime.InteropServices

Namespace WpfApplication.SamplesCS.SyntaxEditor
    Public Partial Class FeaturesTaggersCustomLanguage
        Inherits Window
        Private syntaxEditor As RadSyntaxEditor
        Public Sub New()
            Me.InitializeComponent()
            ' >> radsyntaxeditor-features-taggers-custom-language-block_2-vb
            Dim pythonTagger = New PythonTagger(syntaxEditor)
            If Not syntaxEditor.TaggersRegistry.IsTaggerRegistered(pythonTagger) Then
                syntaxEditor.TaggersRegistry.RegisterTagger(pythonTagger)
            End If

            syntaxEditor.TextFormatDefinitions.AddLast(ClassificationTypes.NumberLiteral, New TextFormatDefinition(New SolidColorBrush(Colors.Red)))
            syntaxEditor.TextFormatDefinitions.AddLast(ClassificationTypes.Operator, New TextFormatDefinition(New SolidColorBrush(Colors.YellowGreen)))
            syntaxEditor.TextFormatDefinitions.AddLast(PythonTagger.FruitsClassificationType, New TextFormatDefinition(New SolidColorBrush(Colors.LightCoral)))
            ' << radsyntaxeditor-features-taggers-custom-language-block_2-vb
        End Sub

        ' >> radsyntaxeditor-features-taggers-custom-language-block_1-vb
        Public Class PythonTagger
            Inherits WordTaggerBase
            Private Shared ReadOnly Keywords As String() = New String() {"False", "None", "True", "and", "as", "assert", "break", "class", "continue", "def", "del", "elif", "else", "except", "for", "from", "global", "if", "import", "in", "is", "lambda", "nonlocal", "not", "or", "pass", "raise", "finally", "return", "try", "while", "with", "yield"}

            Private Shared ReadOnly Comments As String() = New String() {"#"}

            Private Shared ReadOnly Operators As String() = New String() {"+", "-", "*", "/"}

            Public Shared ReadOnly FruitsClassificationType As ClassificationType = New ClassificationType("Fruits")

            Private Shared ReadOnly Fruits As String() = New String() {"apple", "banana", "blue_berry", "cherry"}

            Private Shared ReadOnly WordsToClassificationType As Dictionary(Of String, ClassificationType) = New Dictionary(Of String, ClassificationType)()

            Shared Sub New()
                WordsToClassificationType = New Dictionary(Of String, ClassificationType)()

                For Each keyword In Keywords
                    WordsToClassificationType.Add(keyword, ClassificationTypes.Keyword)
                Next

                For Each preprocessor In Operators
                    WordsToClassificationType.Add(preprocessor, ClassificationTypes.Operator)
                Next

                For Each comment In Comments
                    WordsToClassificationType.Add(comment, ClassificationTypes.Comment)
                Next

                For Each comment In Fruits
                    WordsToClassificationType.Add(comment, FruitsClassificationType)
                Next
            End Sub

            Public Sub New(editor As RadSyntaxEditor)
                MyBase.New(editor)
            End Sub

            Protected Overrides Function GetWordsToClassificationTypes() As Dictionary(Of String, ClassificationType)
                Return WordsToClassificationType
            End Function

            Protected Overrides Function TryGetClassificationType(word As String, <Out> ByRef classificationType As ClassificationType) As Boolean
                Dim number As Integer

                If Integer.TryParse(word, number) Then
                    classificationType = ClassificationTypes.NumberLiteral
                    Return True
                End If

                Return MyBase.TryGetClassificationType(word, classificationType)
            End Function

            Protected Overrides Sub OnWordSplit(wordCharType As Integer, word As String)
                If wordCharType = 3 AndAlso word.Length > 1 Then
                    AddWord(word, ClassificationTypes.Comment)
                End If
            End Sub

            Protected Overrides Function GetCharType(c As Char) As Integer
                If c = "#"c Then
                    Return 3
                End If

                If c = "_"c Then
                    Return 0
                End If

                If Char.IsWhiteSpace(c) Then
                    Return 1
                End If

                If Char.IsPunctuation(c) OrElse Char.IsSymbol(c) Then
                    Return 2
                End If

                Return 0
            End Function
        End Class
        ' << radsyntaxeditor-features-taggers-custom-language-block_1-vb



    End Class
End Namespace
