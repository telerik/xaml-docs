Imports System.Windows
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.TreeMap
    Public Partial Class PopulatingWithDataRadpivotmap
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreemap-populating-with-data-radpivotmap-block_2-vb
        Public Class TestData
            Public Property Value As Integer
            Public Property Category As String
            Public Property Subcategory As String
        End Class
        ' << radtreemap-populating-with-data-radpivotmap-block_2-vb

        Public Class MainWindow
            Inherits Window
            Private Sub InitializeComponent()
            End Sub

            ' >> radtreemap-populating-with-data-radpivotmap-block_3-vb
            Public Sub New()
                InitializeComponent()
                DataContext = New List(Of TestData)() From {
    New TestData With {
        .Category = "A",
        .Subcategory = "100",
        .Value = 10
    },
    New TestData With {
        .Category = "B",
        .Subcategory = "100",
        .Value = 25
    },
    New TestData With {
        .Category = "C",
        .Subcategory = "200",
        .Value = 40
    },
    New TestData With {
        .Category = "D",
        .Subcategory = "200",
        .Value = 15
    },
    New TestData With {
        .Category = "E",
        .Subcategory = "200",
        .Value = 30
    }
}
            End Sub
            ' << radtreemap-populating-with-data-radpivotmap-block_3-vb
        End Class

    End Class
End Namespace
