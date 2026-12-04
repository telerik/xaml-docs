
Imports System.Windows
Imports System.Windows.Media
Imports System
Imports System.Globalization
Imports System.Windows.Markup

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class PopulatingWithDataBindingToDatabaseBindingToDbModels
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radscheduleview-populating-with-data-binding-to-database-binding-to-db-models-block_1-vb
        Friend NotInheritable Class SolidColorBrushHelper
            Public Shared Function FromNameString(brushName As String) As Brush
                Dim s = "<SolidColorBrush " & "xmlns=" & "'http://schemas.microsoft.com/winfx/2006/xaml/presentation'" & " Color='" & brushName & "' />"

                Try
                    Return CType(XamlReader.Parse(s), Brush)
                Catch __unusedException1__ As Exception
                    Return FromHexString(brushName)
                End Try
            End Function

            Private Shared Function FromHexString(colorArgb As String) As Brush
                Dim colorHex = UInteger.Parse(colorArgb, NumberStyles.HexNumber)
                Dim a As Byte = (&HFF000000UI And colorHex) / &H01000000
                Dim r As Byte = (&H00FF0000 And colorHex) / &H00010000
                Dim g As Byte = (&H0000FF00 And colorHex) / &H00000100
                Dim b As Byte = (&H000000FF And colorHex) / &H00000001
                Return New SolidColorBrush(Color.FromArgb(a, r, g, b))
            End Function
        End Class
        ' << radscheduleview-populating-with-data-binding-to-database-binding-to-db-models-block_1-vb

    End Class
End Namespace
