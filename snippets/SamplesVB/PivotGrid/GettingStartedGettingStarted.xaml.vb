Imports System
Imports System.Collections.Generic
Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Pivot.Core

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class GettingStartedGettingStarted
        Inherits Window
        Public Sub New()
            ' >> radpivotgrid-getting-started-getting-started-block_6-vb
            Me.InitializeComponent()
            TryCast(Resources("LocalDataProvider"), LocalDataSourceProvider).ItemsSource = GeneratePivotData()
            ' << radpivotgrid-getting-started-getting-started-block_6-vb
        End Sub

        ' >> radpivotgrid-getting-started-getting-started-block_2-vb
        Public Class Product
            Public Property Name As String
            Public Property Quantity As Integer
            Public Property Price As Double
            Public Property [Date] As Date
        End Class
        ' << radpivotgrid-getting-started-getting-started-block_2-vb

        ' >> radpivotgrid-getting-started-getting-started-block_3-vb
        Private Shared Function GeneratePivotData() As IList(Of Product)
            Dim PivotData As IList(Of Product) = New List(Of Product)() From {
    New Product() With {
            .Name = "Pen",
            .[Date] = New DateTime(2012, 1, 1, 0, 0, 0),
            .Price = 10.40,
            .Quantity = 148
        },
    New Product() With {
            .Name = "Pen",
            .[Date] = New DateTime(2012, 2, 1, 0, 0, 0),
            .Price = 10.99,
            .Quantity = 122
        },
    New Product() With {
            .Name = "Pen",
            .[Date] = New DateTime(2012, 3, 1, 0, 0, 0),
            .Price = 11.24,
            .Quantity = 80
        },
    New Product() With {
            .Name = "Pen",
            .[Date] = New DateTime(2012, 4, 1, 0, 0, 0),
            .Price = 11.24,
            .Quantity = 90
        },
    New Product() With {
            .Name = "Pen",
            .[Date] = New DateTime(2012, 5, 1, 0, 0, 0),
            .Price = 11.14,
            .Quantity = 140
        },
    New Product() With {
            .Name = "Pen",
            .[Date] = New DateTime(2012, 6, 1, 0, 0, 0),
            .Price = 10.89,
            .Quantity = 162
        },
    New Product() With {
            .Name = "Pen",
            .[Date] = New DateTime(2012, 7, 1, 0, 0, 0),
            .Price = 10.89,
            .Quantity = 181
        },
    New Product() With {
            .Name = "Pen",
            .[Date] = New DateTime(2012, 8, 1, 0, 0, 0),
            .Price = 10.88,
            .Quantity = 180
        },
    New Product() With {
            .Name = "Pen",
            .[Date] = New DateTime(2012, 9, 1, 0, 0, 0),
            .Price = 11.00,
            .Quantity = 116
        },
    New Product() With {
            .Name = "Pen",
            .[Date] = New DateTime(2012, 10, 1, 0, 0, 0),
            .Price = 10.99,
            .Quantity = 128
        },
    New Product() With {
            .Name = "Pen",
            .[Date] = New DateTime(2012, 11, 1, 0, 0, 0),
            .Price = 10.95,
            .Quantity = 145
        },
    New Product() With {
            .Name = "Pen",
            .[Date] = New DateTime(2012, 12, 1, 0, 0, 0),
            .Price = 10.45,
            .Quantity = 189
        },
    New Product() With {
            .Name = "Pencil",
            .[Date] = New DateTime(2012, 1, 1, 0, 0, 0),
            .Price = 5.22,
            .Quantity = 100
        },
    New Product() With {
            .Name = "Pencil",
            .[Date] = New DateTime(2012, 2, 1, 0, 0, 0),
            .Price = 5.99,
            .Quantity = 85
        },
    New Product() With {
            .Name = "Pencil",
            .[Date] = New DateTime(2012, 3, 1, 0, 0, 0),
            .Price = 6.04,
            .Quantity = 80
        },
    New Product() With {
            .Name = "Pencil",
            .[Date] = New DateTime(2012, 4, 1, 0, 0, 0),
            .Price = 6.28,
            .Quantity = 72
        },
    New Product() With {
            .Name = "Pencil",
            .[Date] = New DateTime(2012, 5, 1, 0, 0, 0),
            .Price = 6.12,
            .Quantity = 99
        },
    New Product() With {
            .Name = "Pencil",
            .[Date] = New DateTime(2012, 6, 1, 0, 0, 0),
            .Price = 6.59,
            .Quantity = 40
        },
    New Product() With {
            .Name = "Pencil",
            .[Date] = New DateTime(2012, 7, 1, 0, 0, 0),
            .Price = 6.29,
            .Quantity = 68
        },
    New Product() With {
            .Name = "Pencil",
            .[Date] = New DateTime(2012, 8, 1, 0, 0, 0),
            .Price = 5.99,
            .Quantity = 95
        },
    New Product() With {
            .Name = "Pencil",
            .[Date] = New DateTime(2012, 9, 1, 0, 0, 0),
            .Price = 5.89,
            .Quantity = 120
        },
    New Product() With {
            .Name = "Pencil",
            .[Date] = New DateTime(2012, 10, 1, 0, 0, 0),
            .Price = 5.99,
            .Quantity = 105
        },
    New Product() With {
            .Name = "Pencil",
            .[Date] = New DateTime(2012, 11, 1, 0, 0, 0),
            .Price = 5.96,
            .Quantity = 111
        },
    New Product() With {
            .Name = "Pencil",
            .[Date] = New DateTime(2012, 12, 1, 0, 0, 0),
            .Price = 5.99,
            .Quantity = 108
        },
    New Product() With {
            .Name = "Notebook",
            .[Date] = New DateTime(2012, 1, 1, 0, 0, 0),
            .Price = 22.86,
            .Quantity = 88
        },
    New Product() With {
            .Name = "Notebook",
            .[Date] = New DateTime(2012, 2, 1, 0, 0, 0),
            .Price = 23.02,
            .Quantity = 95
        },
    New Product() With {
            .Name = "Notebook",
            .[Date] = New DateTime(2012, 3, 1, 0, 0, 0),
            .Price = 23.22,
            .Quantity = 102
        },
    New Product() With {
            .Name = "Notebook",
            .[Date] = New DateTime(2012, 4, 1, 0, 0, 0),
            .Price = 21.99,
            .Quantity = 95
        },
    New Product() With {
            .Name = "Notebook",
            .[Date] = New DateTime(2012, 5, 1, 0, 0, 0),
            .Price = 22.45,
            .Quantity = 84
        },
    New Product() With {
            .Name = "Notebook",
            .[Date] = New DateTime(2012, 6, 1, 0, 0, 0),
            .Price = 22.56,
            .Quantity = 96
        },
    New Product() With {
            .Name = "Notebook",
            .[Date] = New DateTime(2012, 7, 1, 0, 0, 0),
            .Price = 22.88,
            .Quantity = 88
        },
    New Product() With {
            .Name = "Notebook",
            .[Date] = New DateTime(2012, 8, 1, 0, 0, 0),
            .Price = 22.42,
            .Quantity = 99
        },
    New Product() With {
            .Name = "Notebook",
            .[Date] = New DateTime(2012, 9, 1, 0, 0, 0),
            .Price = 22.56,
            .Quantity = 111
        },
    New Product() With {
            .Name = "Notebook",
            .[Date] = New DateTime(2012, 10, 1, 0, 0, 0),
            .Price = 22.18,
            .Quantity = 102
        },
    New Product() With {
            .Name = "Notebook",
            .[Date] = New DateTime(2012, 11, 1, 0, 0, 0),
            .Price = 22.93,
            .Quantity = 105
        },
    New Product() With {
            .Name = "Notebook",
            .[Date] = New DateTime(2012, 12, 1, 0, 0, 0),
            .Price = 22.89,
            .Quantity = 122
        }
}

            Return PivotData
        End Function
    End Class
    ' << radpivotgrid-getting-started-getting-started-block_3-vb


    Friend Class RadPivotGrid_GettingStartedWrapper
        ' >> radpivotgrid-getting-started-getting-started-block_8-vb
        Public Class Product
            Public Property Name As String
            Public Property Quantity As Integer
            Public Property Price As Double
            Public Property [Date] As Date
        End Class

        Public Partial Class MainWindow
            Inherits Window
            Public Sub New()
                TryCast(Resources("LocalDataProvider"), LocalDataSourceProvider).ItemsSource = GeneratePivotData()
            End Sub

            Private Shared Function GeneratePivotData() As IList(Of Product)
                Dim PivotData As IList(Of Product) = New List(Of Product)() From {
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 1, 1, 0, 0, 0),
        .Price = 10.40,
        .Quantity = 148
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 2, 1, 0, 0, 0),
        .Price = 10.99,
        .Quantity = 122
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 3, 1, 0, 0, 0),
        .Price = 11.24,
        .Quantity = 80
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 4, 1, 0, 0, 0),
        .Price = 11.24,
        .Quantity = 90
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 5, 1, 0, 0, 0),
        .Price = 11.14,
        .Quantity = 140
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 6, 1, 0, 0, 0),
        .Price = 10.89,
        .Quantity = 162
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 7, 1, 0, 0, 0),
        .Price = 10.89,
        .Quantity = 181
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 8, 1, 0, 0, 0),
        .Price = 10.88,
        .Quantity = 180
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 9, 1, 0, 0, 0),
        .Price = 11.00,
        .Quantity = 116
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 10, 1, 0, 0, 0),
        .Price = 10.99,
        .Quantity = 128
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 11, 1, 0, 0, 0),
        .Price = 10.95,
        .Quantity = 145
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 12, 1, 0, 0, 0),
        .Price = 10.45,
        .Quantity = 189
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 1, 1, 0, 0, 0),
        .Price = 5.22,
        .Quantity = 100
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 2, 1, 0, 0, 0),
        .Price = 5.99,
        .Quantity = 85
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 3, 1, 0, 0, 0),
        .Price = 6.04,
        .Quantity = 80
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 4, 1, 0, 0, 0),
        .Price = 6.28,
        .Quantity = 72
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 5, 1, 0, 0, 0),
        .Price = 6.12,
        .Quantity = 99
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 6, 1, 0, 0, 0),
        .Price = 6.59,
        .Quantity = 40
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 7, 1, 0, 0, 0),
        .Price = 6.29,
        .Quantity = 68
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 8, 1, 0, 0, 0),
        .Price = 5.99,
        .Quantity = 95
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 9, 1, 0, 0, 0),
        .Price = 5.89,
        .Quantity = 120
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 10, 1, 0, 0, 0),
        .Price = 5.99,
        .Quantity = 105
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 11, 1, 0, 0, 0),
        .Price = 5.96,
        .Quantity = 111
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 12, 1, 0, 0, 0),
        .Price = 5.99,
        .Quantity = 108
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 1, 1, 0, 0, 0),
        .Price = 22.86,
        .Quantity = 88
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 2, 1, 0, 0, 0),
        .Price = 23.02,
        .Quantity = 95
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 3, 1, 0, 0, 0),
        .Price = 23.22,
        .Quantity = 102
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 4, 1, 0, 0, 0),
        .Price = 21.99,
        .Quantity = 95
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 5, 1, 0, 0, 0),
        .Price = 22.45,
        .Quantity = 84
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 6, 1, 0, 0, 0),
        .Price = 22.56,
        .Quantity = 96
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 7, 1, 0, 0, 0),
        .Price = 22.88,
        .Quantity = 88
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 8, 1, 0, 0, 0),
        .Price = 22.42,
        .Quantity = 99
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 9, 1, 0, 0, 0),
        .Price = 22.56,
        .Quantity = 111
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 10, 1, 0, 0, 0),
        .Price = 22.18,
        .Quantity = 102
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 11, 1, 0, 0, 0),
        .Price = 22.93,
        .Quantity = 105
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 12, 1, 0, 0, 0),
        .Price = 22.89,
        .Quantity = 122
    }
}

                Return PivotData
            End Function
        End Class
        ' << radpivotgrid-getting-started-getting-started-block_8-vb
    End Class
    Namespace RadPivotGrid_GettingStarted
        ' >> radpivotgrid-getting-started-getting-started-block_10-vb
        Public Class Product
            Public Property Name As String
            Public Property Quantity As Integer
            Public Property Price As Double
            Public Property [Date] As Date
        End Class

        Public Partial Class MainPage
            Inherits UserControl
            Public Sub New()
                TryCast(Resources("LocalDataProvider"), LocalDataSourceProvider).ItemsSource = GeneratePivotData()
            End Sub

            Private Shared Function GeneratePivotData() As IList(Of Product)
                Dim PivotData As IList(Of Product) = New List(Of Product)() From {
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 1, 1, 0, 0, 0),
        .Price = 10.40,
        .Quantity = 148
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 2, 1, 0, 0, 0),
        .Price = 10.99,
        .Quantity = 122
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 3, 1, 0, 0, 0),
        .Price = 11.24,
        .Quantity = 80
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 4, 1, 0, 0, 0),
        .Price = 11.24,
        .Quantity = 90
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 5, 1, 0, 0, 0),
        .Price = 11.14,
        .Quantity = 140
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 6, 1, 0, 0, 0),
        .Price = 10.89,
        .Quantity = 162
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 7, 1, 0, 0, 0),
        .Price = 10.89,
        .Quantity = 181
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 8, 1, 0, 0, 0),
        .Price = 10.88,
        .Quantity = 180
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 9, 1, 0, 0, 0),
        .Price = 11.00,
        .Quantity = 116
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 10, 1, 0, 0, 0),
        .Price = 10.99,
        .Quantity = 128
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 11, 1, 0, 0, 0),
        .Price = 10.95,
        .Quantity = 145
    },
    New Product() With {
        .Name = "Pen",
        .[Date] = New DateTime(2012, 12, 1, 0, 0, 0),
        .Price = 10.45,
        .Quantity = 189
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 1, 1, 0, 0, 0),
        .Price = 5.22,
        .Quantity = 100
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 2, 1, 0, 0, 0),
        .Price = 5.99,
        .Quantity = 85
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 3, 1, 0, 0, 0),
        .Price = 6.04,
        .Quantity = 80
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 4, 1, 0, 0, 0),
        .Price = 6.28,
        .Quantity = 72
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 5, 1, 0, 0, 0),
        .Price = 6.12,
        .Quantity = 99
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 6, 1, 0, 0, 0),
        .Price = 6.59,
        .Quantity = 40
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 7, 1, 0, 0, 0),
        .Price = 6.29,
        .Quantity = 68
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 8, 1, 0, 0, 0),
        .Price = 5.99,
        .Quantity = 95
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 9, 1, 0, 0, 0),
        .Price = 5.89,
        .Quantity = 120
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 10, 1, 0, 0, 0),
        .Price = 5.99,
        .Quantity = 105
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 11, 1, 0, 0, 0),
        .Price = 5.96,
        .Quantity = 111
    },
    New Product() With {
        .Name = "Pencil",
        .[Date] = New DateTime(2012, 12, 1, 0, 0, 0),
        .Price = 5.99,
        .Quantity = 108
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 1, 1, 0, 0, 0),
        .Price = 22.86,
        .Quantity = 88
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 2, 1, 0, 0, 0),
        .Price = 23.02,
        .Quantity = 95
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 3, 1, 0, 0, 0),
        .Price = 23.22,
        .Quantity = 102
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 4, 1, 0, 0, 0),
        .Price = 21.99,
        .Quantity = 95
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 5, 1, 0, 0, 0),
        .Price = 22.45,
        .Quantity = 84
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 6, 1, 0, 0, 0),
        .Price = 22.56,
        .Quantity = 96
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 7, 1, 0, 0, 0),
        .Price = 22.88,
        .Quantity = 88
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 8, 1, 0, 0, 0),
        .Price = 22.42,
        .Quantity = 99
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 9, 1, 0, 0, 0),
        .Price = 22.56,
        .Quantity = 111
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 10, 1, 0, 0, 0),
        .Price = 22.18,
        .Quantity = 102
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 11, 1, 0, 0, 0),
        .Price = 22.93,
        .Quantity = 105
    },
    New Product() With {
        .Name = "Notebook",
        .[Date] = New DateTime(2012, 12, 1, 0, 0, 0),
        .Price = 22.89,
        .Quantity = 122
    }
}
                Return PivotData
            End Function
        End Class
        ' << radpivotgrid-getting-started-getting-started-block_10-vb
    End Namespace
End Namespace
