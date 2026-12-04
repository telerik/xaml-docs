Imports System.Windows
Imports System.Collections.Generic
Imports System

Namespace WpfApplication.SamplesCS.Timeline
    Public Partial Class PopulatingWithDataDatabinding
        Inherits Window

        ' >> radtimeline-populating-with-data-databinding-block_2-vb
        Public Class Product
            Public Property Data As IEnumerable(Of Item)

            Public Property StartDate As Date
            Public Property EndDate As Date
        End Class

        Public Class Item
            Public Property Duration As TimeSpan
            Public Property [Date] As Date
        End Class
        ' << radtimeline-populating-with-data-databinding-block_2-vb

        ' >> radtimeline-populating-with-data-databinding-block_4-vb
        Public Sub New() 'MainWindow in WPF
            Me.InitializeComponent()

            Dim startDate = New DateTime(2010, 1, 1)
            Dim endDate = New DateTime(2012, 2, 1)

            Dim items = New List(Of Item)()
            Dim r As Random = New Random()
            Dim i = startDate

            While i < endDate
                items.Add(New Item() With {
                    .[Date] = i,
                    .Duration = TimeSpan.FromDays(r.Next(50, 100))
                })
                i = i.AddMonths(1)
            End While

            For index = 0 To 14
                items.Add(New Item() With {
    .[Date] = startDate.AddMonths(r.Next(0, 25)).AddDays(15)
})
            Next

            DataContext = New Product() With {
                .Data = items,
                .StartDate = startDate,
                .EndDate = endDate
            }
        End Sub
        ' << radtimeline-populating-with-data-databinding-block_4-vb

    End Class
End Namespace
