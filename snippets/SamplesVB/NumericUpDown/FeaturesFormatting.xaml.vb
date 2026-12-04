Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Globalization

Namespace WpfApplication.SamplesCS.NumericUpDown
    Public Partial Class FeaturesFormatting
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class FormattingSample1
            ' >> radnumericupdown-features-formatting-block_1-vb
            Private Function TestMethod() As RadNumericUpDown
                Dim numeric As RadNumericUpDown = New RadNumericUpDown()
                numeric.Value = 15.50
                numeric.ValueFormat = ValueFormat.Numeric
                numeric.NumberFormatInfo = New NumberFormatInfo() With {
                    .NumberDecimalDigits = 0
                }
                'ContentText is "16"
                Return numeric
            End Function
            ' << radnumericupdown-features-formatting-block_1-vb
        End Class

        Private Class FormattingSample2
            ' >> radnumericupdown-features-formatting-block_3-vb
            Private Function TestMethod() As RadNumericUpDown
                Dim numeric As RadNumericUpDown = New RadNumericUpDown()
                numeric.Value = 15.50
                numeric.ValueFormat = ValueFormat.Currency
                numeric.NumberFormatInfo = New NumberFormatInfo() With {
                    .CurrencyDecimalDigits = 2
                }
                'ContentText is "$15.50"
                Return numeric
            End Function
            ' << radnumericupdown-features-formatting-block_3-vb
        End Class

        Private Class FormattingSample3
            ' >> radnumericupdown-features-formatting-block_5-vb
            Private Function TestMethod() As RadNumericUpDown
                Dim numeric As RadNumericUpDown = New RadNumericUpDown()
                numeric.Value = 15.50
                numeric.ValueFormat = ValueFormat.Percentage
                numeric.NumberFormatInfo = New NumberFormatInfo() With {
                    .PercentDecimalDigits = 1
                }
                'ContentText is "%1500.5"
                Return numeric
            End Function
            ' << radnumericupdown-features-formatting-block_5-vb
        End Class

        Private Class FormattingSample4
            ' >> radnumericupdown-features-formatting-block_7-vb
            Private Function TestMethod() As RadNumericUpDown
                Dim numeric As RadNumericUpDown = New RadNumericUpDown()
                numeric.Value = 10
                numeric.ValueFormat = ValueFormat.Numeric
                numeric.NumberFormatInfo = New NumberFormatInfo() With {
                    .NumberDecimalDigits = 2
                }
                numeric.CustomUnit = "meters"
                'the display result is "10.00 meters"
                Return numeric
            End Function
            ' << radnumericupdown-features-formatting-block_7-vb
        End Class

    End Class
End Namespace
