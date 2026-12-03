Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.Sparkline
    Public Partial Class GettingStartedSparklineGettingStartedTypes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
    ' >> radsparkline-getting-started-sparkline-getting-started-types-block_2-vb
    Public Class MyCost
        Public Property Cost As Double
        Public Property UnitCost As Double
    End Class

    Public Class ViewModel
        Private costsField As ObservableCollection(Of MyCost)

        Public ReadOnly Property Costs As ObservableCollection(Of MyCost)
            Get
                If costsField Is Nothing Then
                    costsField = New ObservableCollection(Of MyCost)() From {
    New MyCost() With {
.Cost = 1,
.UnitCost = 2
},
    New MyCost() With {
.Cost = 2,
.UnitCost = 4
},
    New MyCost() With {
.Cost = 3,
.UnitCost = 6
},
    New MyCost() With {
.Cost = 4,
.UnitCost = 4
},
    New MyCost() With {
.Cost = 5,
.UnitCost = -1
}
}
                End If

                Return costsField
            End Get
        End Property
    End Class
    ' << radsparkline-getting-started-sparkline-getting-started-types-block_2-vb
End Namespace
