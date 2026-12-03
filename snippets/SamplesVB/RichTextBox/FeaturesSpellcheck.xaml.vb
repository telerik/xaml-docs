Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports Telerik.Windows.Documents.Proofing

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesSpellcheck
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        ' >> radrichtextbox-features-spellcheck-block_2-vb
        Private Sub LoadDictionary(tdfFileStream As Stream)
            Dim dictionary As RadDictionary = New RadDictionary()
            dictionary.Load(tdfFileStream)
            CType(radRichTextBox.SpellChecker, DocumentSpellChecker).AddDictionary(dictionary, CultureInfo.InvariantCulture)
        End Sub
        ' << radrichtextbox-features-spellcheck-block_2-vb

        Private Sub LoadWords(stream As Stream)
            ' >> radrichtextbox-features-spellcheck-block_3-vb
            Dim dictionary As RadWordsDictionary = New RadWordsDictionary()
            dictionary.Load(stream)
            ' << radrichtextbox-features-spellcheck-block_3-vb
        End Sub

        Private Sub LoadWords()
            ' >> radrichtextbox-features-spellcheck-block_5-vb
            Dim words As List(Of String) = New List(Of String)()
            words.Add("Test")
            words.Add("Teacher")
            words.Add("Sister")

            Dim dictionary As RadWordsDictionary = New RadWordsDictionary()
            dictionary.Load(words)
            ' << radrichtextbox-features-spellcheck-block_5-vb
        End Sub

        ' >> radrichtextbox-features-spellcheck-block_8-vb
        Private Sub CreateCustomDictionary()
            Dim dictionary As RadIsolatedStorageCustomDictionary = New RadIsolatedStorageCustomDictionary(IsolatedStorageScope.Site, "CustomDictionary.txt")
            Dim spellchecker As DocumentSpellChecker = New DocumentSpellChecker(dictionary)
            radRichTextBox.SpellChecker = spellchecker
        End Sub
        ' << radrichtextbox-features-spellcheck-block_8-vb

        Private Sub AddWord()
            ' >> radrichtextbox-features-spellcheck-block_10-vb
            radRichTextBox.SpellChecker.AddWord("RadRichTextBox", CultureInfo.InvariantCulture)
            ' << radrichtextbox-features-spellcheck-block_10-vb
        End Sub

        ' >> radrichtextbox-features-spellcheck-block_12-vb
        Private Sub LoadDictionaryWithCulture(tdfFileStream As Stream)
            Dim dictionary As RadDictionary = New RadDictionary()
            dictionary.Load(tdfFileStream)
            CType(radRichTextBox.SpellChecker, DocumentSpellChecker).AddDictionary(dictionary, New CultureInfo("de-DE"))
        End Sub
        ' << radrichtextbox-features-spellcheck-block_12-vb

    End Class
End Namespace
