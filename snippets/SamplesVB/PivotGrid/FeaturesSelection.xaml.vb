Imports System.Windows

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpivotgrid-features-selection-block_3-xaml
            Dim result = Clipboard.GetText(TextDataFormat.Text)
            ' << radpivotgrid-features-selection-block_3-xaml
        End Sub

    End Class
End Namespace
