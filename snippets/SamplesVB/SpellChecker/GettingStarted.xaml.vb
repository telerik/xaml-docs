Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.SpellChecker
    Public Partial Class GettingStarted
        Inherits Window
        Private textBox1 As Controls.TextBox = New Controls.TextBox()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radspellchecker-getting-started-block_1-vb
        Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
            RadSpellChecker.Check(textBox1, SpellCheckingMode.WordByWord)
        End Sub
        ' << radspellchecker-getting-started-block_1-vb

    End Class
End Namespace
