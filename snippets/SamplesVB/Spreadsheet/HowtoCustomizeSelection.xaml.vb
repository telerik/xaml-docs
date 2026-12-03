Imports System.Windows
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class HowtoCustomizeSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radspreadsheet-howto-customize-selection-block_3-vb
            Dim strokeBrush As Brush = New SolidColorBrush(Colors.Green)
            Dim fillBrush As Brush = New SolidColorBrush(Colors.GreenYellow)
            fillBrush.Opacity = 0.5

            Me.radSpreadsheet.SelectionFill = fillBrush
            Me.radSpreadsheet.SelectionStroke = strokeBrush
            Me.radSpreadsheet.SelectionStrokeThickness = 2
            ' << radspreadsheet-howto-customize-selection-block_3-vb
        End Sub



    End Class
End Namespace
