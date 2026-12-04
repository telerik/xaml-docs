Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.NumericUpDown
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radnumericupdown-events-block_1-vb
        Private Sub NumericUpDown_ValueChanged(sender As Object, e As RadRangeBaseValueChangedEventArgs)
            Call MessageBox.Show("New value is: " & e.NewValue.ToString() & vbLf & "Old value was: " & e.OldValue.ToString())
        End Sub
        ' << radnumericupdown-events-block_1-vb

    End Class
End Namespace
