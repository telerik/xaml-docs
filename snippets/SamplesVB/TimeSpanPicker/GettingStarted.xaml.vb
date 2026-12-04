Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.TimeSpanPicker
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block2Wrapper()
            ' >> radtimespanpicker-getting-started-block_2-vb
            Dim timeSpanPicker As RadTimeSpanPicker = New RadTimeSpanPicker()
            timeSpanPicker.GenerateDefaultComponents = True
            ' << radtimespanpicker-getting-started-block_2-vb
        End Sub

    End Class
End Namespace
