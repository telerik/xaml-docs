Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.SpellChecker
    Public Partial Class FeaturesSpellcheckingGridcell
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radspellchecker-features-spellchecking-gridcell-block_2-vb
        Private Sub spellcheckBButton_Click(sender As Object, e As RoutedEventArgs)
            RadGridViewSpellCheckHelper.CheckChildControl(Me.radGridView, "textBox1")
        End Sub
        ' << radspellchecker-features-spellchecking-gridcell-block_2-vb

        Private Sub spellcheckTBButton_Click(sender As Object, e As RoutedEventArgs)
        End Sub

    End Class
End Namespace
