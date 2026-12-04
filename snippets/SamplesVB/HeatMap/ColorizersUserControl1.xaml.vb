Imports System.Windows.Controls
Imports System.Windows.Media
Imports System.Collections.Generic
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.HeatMap

Namespace WpfApplication.SamplesCS.HeatMap
    Public Partial Class ColorizersUserControl1
        Inherits UserControl
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetValueGradientColorizer()
            ' >> radheatmap-colorizers-heatmapvaluegradientcolorizer-vb
            Dim ValueGradientColorizer1 As HeatMapValueGradientColorizer = New HeatMapValueGradientColorizer()
            ValueGradientColorizer1.GradientStops.Add(New GradientStop() With {
                .Color = New Color() With {
                    .R = 217,
                    .G = 231,
                    .B = 241,
                    .A = 255
                },
                .Offset = 0
            })
            ValueGradientColorizer1.GradientStops.Add(New GradientStop() With {
                .Color = New Color() With {
                    .R = 1,
                    .G = 81,
                    .B = 140,
                    .A = 255
                },
                .Offset = 1
            })
            Me.memberMapping1.Colorizer = ValueGradientColorizer1
            ' << radheatmap-colorizers-heatmapvaluegradientcolorizer-vb
        End Sub

        Private Sub SetRangeColorizer()
            ' >> radheatmap-colorizers-heatmaprangecolorizer-vb
            Dim RangeColorizer1 As HeatMapRangeColorizer = New HeatMapRangeColorizer() With {
                .IsAbsolute = True
            }
            RangeColorizer1.Colors.Add(New HeatMapRangeColor() With {
                .Color = New Color() With {
                    .R = 217,
                    .G = 231,
                    .B = 241,
                    .A = 255
                },
                .From = 19,
                .[To] = 22
            })
            RangeColorizer1.Colors.Add(New HeatMapRangeColor() With {
                .Color = New Color() With {
                    .R = 164,
                    .G = 194,
                    .B = 216,
                    .A = 255
                },
                .From = 23,
                .[To] = 26
            })
            RangeColorizer1.Colors.Add(New HeatMapRangeColor() With {
                .Color = New Color() With {
                    .R = 110,
                    .G = 156,
                    .B = 191,
                    .A = 255
                },
                .From = 27,
                .[To] = 30
            })
            RangeColorizer1.Colors.Add(New HeatMapRangeColor() With {
                .Color = New Color() With {
                    .R = 55,
                    .G = 118,
                    .B = 165,
                    .A = 255
                },
                .From = 31,
                .[To] = 34
            })
            RangeColorizer1.Colors.Add(New HeatMapRangeColor() With {
                .Color = New Color() With {
                    .R = 1,
                    .G = 81,
                    .B = 140,
                    .A = 255
                },
                .From = 35,
                .[To] = 40
            })
            Me.memberMapping2.Colorizer = RangeColorizer1
            ' << radheatmap-colorizers-heatmaprangecolorizer-vb
        End Sub

        Private Sub SetDesaturationColorizer()
            ' >> radheatmap-colorizers-heatmapdesaturationcolorizer-vb
            Dim DesaturationColorizer1 As HeatMapDesaturationColorizer = New HeatMapDesaturationColorizer() With {
    .StartColor = New Color() With {
        .R = 1,
        .G = 81,
        .B = 140,
        .A = 255
    },
    .[To] = 0.1
}
            Me.memberMapping3.Colorizer = DesaturationColorizer1
            ' << radheatmap-colorizers-heatmapdesaturationcolorizer-vb
        End Sub

        Public Partial Class MainPage
            Private radHeatMap As RadHeatMap = New RadHeatMap()
            Private Sub InitializeComponent()
            End Sub
        End Class

        ' >> radheatmap-colorizers-heatmapdesaturationcolorizer-complete-vb
        Public Partial Class MainPage
            Inherits UserControl
            Public Sub New()
                InitializeComponent()
                radHeatMap.Definition.ItemsSource = CreateData()
            End Sub

            Public Function CreateData() As List(Of Car)
                Dim result = New List(Of Car)() From {
    New Car() With {
        .Name = "Car 1",
        .Price = 20590,
        .HorsePower = 70,
        .MilesPerGallon = 37,
        .TopSpeed = 60
    },
    New Car() With {
        .Name = "Car 2",
        .Price = 21990,
        .HorsePower = 70,
        .MilesPerGallon = 37,
        .TopSpeed = 60
    },
    New Car() With {
        .Name = "Car 3",
        .Price = 23200,
        .HorsePower = 140,
        .MilesPerGallon = 28,
        .TopSpeed = 110
    },
    New Car() With {
        .Name = "Car 4",
        .Price = 27500,
        .HorsePower = 140,
        .MilesPerGallon = 28,
        .TopSpeed = 110
    },
    New Car() With {
        .Name = "Car 5",
        .Price = 28200,
        .HorsePower = 160,
        .MilesPerGallon = 31,
        .TopSpeed = 120
    },
    New Car() With {
        .Name = "Car 6",
        .Price = 29500,
        .HorsePower = 90,
        .MilesPerGallon = 35,
        .TopSpeed = 80
    },
    New Car() With {
        .Name = "Car 7",
        .Price = 31200,
        .HorsePower = 160,
        .MilesPerGallon = 31,
        .TopSpeed = 120
    },
    New Car() With {
        .Name = "Car 8",
        .Price = 32200,
        .HorsePower = 90,
        .MilesPerGallon = 35,
        .TopSpeed = 80
    },
    New Car() With {
        .Name = "Car 9",
        .Price = 35200,
        .HorsePower = 115,
        .MilesPerGallon = 29,
        .TopSpeed = 90
    },
    New Car() With {
        .Name = "Car 10",
        .Price = 36700,
        .HorsePower = 115,
        .MilesPerGallon = 29,
        .TopSpeed = 90
    },
    New Car() With {
        .Name = "Car 11",
        .Price = 38200,
        .HorsePower = 130,
        .MilesPerGallon = 24,
        .TopSpeed = 140
    },
    New Car() With {
        .Name = "Car 12",
        .Price = 39700,
        .HorsePower = 130,
        .MilesPerGallon = 24,
        .TopSpeed = 140
    },
    New Car() With {
        .Name = "Car 13",
        .Price = 41500,
        .HorsePower = 326,
        .MilesPerGallon = 16,
        .TopSpeed = 150
    },
    New Car() With {
        .Name = "Car 14",
        .Price = 42200,
        .HorsePower = 326,
        .MilesPerGallon = 16,
        .TopSpeed = 150
    },
    New Car() With {
        .Name = "Car 15",
        .Price = 43500,
        .HorsePower = 276,
        .MilesPerGallon = 25,
        .TopSpeed = 162
    },
    New Car() With {
        .Name = "Car 16",
        .Price = 43500,
        .HorsePower = 276,
        .MilesPerGallon = 25,
        .TopSpeed = 162
    }
}

                Return result
            End Function
        End Class

        Public Class Car
            Public Property Name As String
            Public Property MilesPerGallon As Integer
            Public Property TopSpeed As Integer
            Public Property Price As Integer
            Public Property HorsePower As Integer
        End Class
        ' << radheatmap-colorizers-heatmapdesaturationcolorizer-complete-vb
    End Class
End Namespace
