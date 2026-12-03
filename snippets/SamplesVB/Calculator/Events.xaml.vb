Imports System.Windows

Namespace WpfApplication.SamplesCS.Calculator
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcalculator-events-block_1-vb
        Private Sub RadCalculator_ValueChanged(sender As Object, e As Telerik.Windows.Controls.Calculator.ValueChangedEventArgs)
            Dim oldValue = e.OldValue
            Dim newValue = e.NewValue
        End Sub
        ' << radcalculator-events-block_1-vb
    End Class
End Namespace
