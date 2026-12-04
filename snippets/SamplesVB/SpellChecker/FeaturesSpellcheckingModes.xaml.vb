Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Documents.Proofing

Namespace WpfApplication.SamplesCS.SpellChecker
    Public Partial Class FeaturesSpellcheckingModes
        Inherits Window
        Private textBox1 As TextBox = New TextBox()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class Block1Example
            Private textBox1 As TextBox = New TextBox()

            ' >> radspellchecker-features-spellchecking-modes-block_1-vb
            Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
                RadSpellChecker.Check(textBox1, SpellCheckingMode.WordByWord)
            End Sub
            ' << radspellchecker-features-spellchecking-modes-block_1-vb
        End Class

        Private Class Block2Example
            Private textBox1 As TextBox = New TextBox()

            ' >> radspellchecker-features-spellchecking-modes-block_2-vb
            Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
                RadSpellChecker.Check(textBox1, SpellCheckingMode.AllAtOnce)
            End Sub
            ' << radspellchecker-features-spellchecking-modes-block_2-vb
        End Class

        Private Class MainPage
            Private Sub InitializeComponent()
            End Sub

            ' >> radspellchecker-features-spellchecking-modes-block_3-vb
            Public Sub New()
                InitializeComponent()

                Call ControlSpellCheckersManager.RegisterControlSpellChecker(New TextBoxSpellChecker())

                Call ControlSpellCheckersManager.RegisterControlSpellChecker(New RadRichTextBoxSpellChecker())
                Dim controlSpellchecker = ControlSpellCheckersManager.GetControlSpellChecker(GetType(RadRichTextBox))
                Dim spellChecker = controlSpellchecker.SpellChecker
                Dim documentSpellChecker = CType(spellChecker, DocumentSpellChecker)
                documentSpellChecker.AddDictionary(New RadEn_USDictionary(), New CultureInfo("en-US"))
            End Sub

            ' << radspellchecker-features-spellchecking-modes-block_3-vb
        End Class

    End Class
End Namespace
