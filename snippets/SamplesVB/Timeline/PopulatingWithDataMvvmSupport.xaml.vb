Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports System

Namespace WpfApplication.SamplesCS.Timeline
    Public Partial Class PopulatingWithDataMvvmSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtimeline-populating-with-data-mvvm-support-block_2-vb
        Public Class Product
            Public Property Duration As TimeSpan
            Public Property [Date] As Date

            Public Shared Function GetData(count As Integer) As ObservableCollection(Of Product)
                Dim startDate = New DateTime(2010, 1, 1)
                Dim endDate = New DateTime(2012, 2, 1)
                Dim r As Random = New Random()
                Dim result As ObservableCollection(Of Product) = New ObservableCollection(Of Product)()

                Dim i = startDate

                While i < endDate
                    result.Add(New Product() With {
                        .[Date] = i,
                        .Duration = TimeSpan.FromDays(r.Next(50, 100))
                    })
                    i = i.AddMonths(1)
                End While

                For index = 0 To 14
                    result.Add(New Product() With {
    .[Date] = startDate.AddMonths(r.Next(0, 25)).AddDays(15)
})
                Next

                Return result
            End Function
        End Class
        ' << radtimeline-populating-with-data-mvvm-support-block_2-vb

        ' >> radtimeline-populating-with-data-mvvm-support-block_4-vb
        Public Class ExampleViewModel
            Inherits ViewModelBase
            Private _data As ObservableCollection(Of Product)
            Public Property Data As ObservableCollection(Of Product)
                Get
                    Return _data
                End Get
                Set(value As ObservableCollection(Of Product))
                    If _data IsNot value Then
                        _data = value
                        OnPropertyChanged("Data")
                    End If
                End Set
            End Property

            Public Sub New()
                Data = Product.GetData(15)
            End Sub
        End Class
        ' << radtimeline-populating-with-data-mvvm-support-block_4-vb

    End Class
End Namespace
