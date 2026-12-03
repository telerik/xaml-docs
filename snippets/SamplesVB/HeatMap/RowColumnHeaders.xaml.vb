Imports System.Windows
Imports System
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.HeatMap
    Public Partial Class RowColumnHeaders
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Partial Class MainWindow
            Private Sub InitializeComponent()
            End Sub
        End Class

        ' >> radheatmap-row-column-headers-example_3_creating_the_model-vb
        Public Class TempInfo
            Public Property Year As Integer
            Public Property Month As String
            Public Property Temperature As Double
        End Class
        ' << radheatmap-row-column-headers-example_3_creating_the_model-vb

        ' >> radheatmap-row-column-headers-example_4_populating_the_radheatmap_control-vb
        Public Partial Class MainWindow
            Inherits Window
            Public Sub New()
                InitializeComponent()
                PrepareData()
            End Sub

            Private Sub PrepareData()
                Dim year = 2018
                Dim months = New String(5) {"Jan", "Feb", "Mar", "Apr", "May", "Jun"}
                Dim randomNumberGenerator = New Random()

                Dim source = New ObservableCollection(Of TempInfo)()
                For i = 0 To months.Length - 1
                    For k = 0 To 5
                        Dim info = New TempInfo() With {
                            .Year = year + k,
                            .Month = months(i),
                            .Temperature = randomNumberGenerator.Next(10, 300)
                        }
                        source.Add(info)
                    Next
                Next

                DataContext = source
            End Sub
        End Class
        ' << radheatmap-row-column-headers-example_4_populating_the_radheatmap_control-vb
    End Class
End Namespace
