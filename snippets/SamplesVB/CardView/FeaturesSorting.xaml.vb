Imports System.Collections.ObjectModel
Imports System.ComponentModel
Imports System.Windows
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.CardView
    Public Partial Class FeaturesSortingWindow
        Inherits Window
        ' >> radcardview-features-sorting-example_3_setting_the_datacontext-vb
        Public Sub New()
            Me.InitializeComponent()
            DataContext = New MainViewModel()
        End Sub
        ' << radcardview-features-sorting-example_3_setting_the_datacontext-vb


        ' >> radcardview-features-sorting-example_2_defining_the_model-vb
        Public Class CardInfo
            Public Property Header As String
            Public Property Name As String
            Public Property Number As Integer
            Public Property Category As String
        End Class

        Public Class MainViewModel
            Private _Items As System.Collections.ObjectModel.ObservableCollection(Of WpfApplication.SamplesCS.CardView.FeaturesSortingWindow.CardInfo), _CollectionView As Telerik.Windows.Data.QueryableCollectionView

            Public Property Items As ObservableCollection(Of CardInfo)
                Get
                    Return _Items
                End Get
                Private Set(value As ObservableCollection(Of CardInfo))
                    _Items = value
                End Set
            End Property

            Public Property CollectionView As QueryableCollectionView
                Get
                    Return _CollectionView
                End Get
                Private Set(value As QueryableCollectionView)
                    _CollectionView = value
                End Set
            End Property

            Public Sub New()
                Dim counter = 0
                Items = New ObservableCollection(Of CardInfo)()
                For g = 0 To 2
                    For i = 0 To 5
                        Items.Add(New CardInfo() With {
    .Header = "Card " & counter.ToString(),
    .Name = "Name " & counter.ToString(),
    .Number = counter,
    .Category = "Category " & g.ToString()
})
                        counter += 1
                    Next
                Next

                CollectionView = New QueryableCollectionView(Items)
                CollectionView.SortDescriptors.Add(New SortDescriptor() With {
                    .Member = "Name",
                    .SortDirection = ListSortDirection.Descending
                })
            End Sub
        End Class
        ' << radcardview-features-sorting-example_2_defining_the_model-vb


    End Class
End Namespace
