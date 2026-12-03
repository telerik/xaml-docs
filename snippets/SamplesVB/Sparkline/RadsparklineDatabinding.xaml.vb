Imports System
Imports System.Collections.Generic
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.Sparkline
    Public Partial Class RadsparklineDatabinding
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radsparkline-radsparkline-databinding-block_3-vb
            Dim r As Random = New Random()
            Dim myData As List(Of Double) = New List(Of Double)()
            For i = 0 To 19
                myData.Add(r.Next(0, 100))
            Next
            Me.myLinearSparkline.ItemsSource = myData
            ' << radsparkline-radsparkline-databinding-block_3-vb
        End Sub



        ' >> radsparkline-radsparkline-databinding-block_6-vb
        Public Partial Class MainPage
            Inherits UserControl
            Public Sub SetDataContext()
                Dim today = Date.Today

                Dim data As List(Of MyCost) = New List(Of MyCost)() From {
    New MyCost() With {
        .Cost = 1,
        .UnitCost = 2,
        .MyDate = today
    },
    New MyCost() With {
        .Cost = 2,
        .UnitCost = 4,
        .MyDate = today.AddDays(1)
    },
    New MyCost() With {
        .Cost = 3,
        .UnitCost = 6,
        .MyDate = today.AddDays(2)
    },
    New MyCost() With {
        .Cost = 4,
        .UnitCost = 4,
        .MyDate = today.AddDays(3)
    },
    New MyCost() With {
        .Cost = 5,
        .UnitCost = 8,
        .MyDate = today.AddDays(4)
    }
}
                DataContext = data
            End Sub
        End Class

        Public Class MyCost
            Public Property Cost As Double
            Public Property UnitCost As Double
            Public Property MyDate As Date
        End Class
        ' << radsparkline-radsparkline-databinding-block_6-vb

    End Class
End Namespace
