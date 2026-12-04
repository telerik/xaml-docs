Imports System.Windows.Controls
Imports System
Imports System.Collections.Generic
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.HeatMap
    Public Partial Class ColorizersUserControl2
        Inherits UserControl
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Partial Class MainPage
            Private radHeatMap As RadHeatMap = New RadHeatMap()
            Private Sub InitializeComponent()
            End Sub
        End Class

        Public Partial Class MainPage
            ' >> radheatmap-colorizers-heatmapdesaturationcolorizer-categorical-vb
            Public Sub New()
                InitializeComponent()
                radHeatMap.Definition.ItemsSource = CreateWeatherData()
            End Sub

            Public Function CreateWeatherData() As List(Of MonthlyTemp)
                Dim time = New DateTime(2004, 1, 1)
                Dim result = New List(Of MonthlyTemp)()
                Dim r As Random = New Random()

                For i = 0 To 4
                    For a = 0 To 2
                        result.Add(New MonthlyTemp(time, r.Next(0, 10)))
                        time = time.AddMonths(1)
                    Next
                    For a = 0 To 2
                        result.Add(New MonthlyTemp(time, r.Next(10, 20)))
                        time = time.AddMonths(1)
                    Next
                    For a = 0 To 2
                        result.Add(New MonthlyTemp(time, r.Next(20, 30)))
                        time = time.AddMonths(1)
                    Next
                    For a = 0 To 2
                        result.Add(New MonthlyTemp(time, r.Next(10, 20)))
                        time = time.AddMonths(1)
                    Next
                Next
                Return result
            End Function

            Public Class MonthlyTemp
                Public Property Time As Date
                Public Property Temp As Double
                Public Sub New(time As Date, temp As Double)
                    Me.Time = time
                    Me.Temp = temp
                End Sub
            End Class
            ' << radheatmap-colorizers-heatmapdesaturationcolorizer-categorical-vb
        End Class
    End Class
End Namespace
