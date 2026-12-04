Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.HeatMap
    Public Partial Class Colorizers
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Partial Class MainPage
            Private radHeatMap As RadHeatMap = New RadHeatMap()
            Private Sub InitializeComponent()
            End Sub
        End Class

        ' >> radheatmap-colorizers-block_1-vb
        Public Partial Class MainPage
            Inherits UserControl
            Public Sub New()
                InitializeComponent()
                radHeatMap.Definition.ItemsSource = CreateData()
            End Sub

            Public Function CreateData() As List(Of Car)
                Dim temp = New List(Of Car)() From {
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

                Return temp
            End Function
        End Class
        Public Class Car
            Public Property Name As String
            Public Property MilesPerGallon As Integer
            Public Property TopSpeed As Integer
            Public Property Price As Integer
            Public Property HorsePower As Integer
        End Class
        ' << radheatmap-colorizers-block_1-vb
    End Class
End Namespace
