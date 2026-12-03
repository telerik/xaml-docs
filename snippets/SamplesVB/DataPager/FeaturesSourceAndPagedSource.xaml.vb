Imports Telerik.Windows.Data
Imports System.Collections
Imports System.Linq
Imports System.Windows

Namespace WpfApplication.SamplesCS.DataPager
    Public Class PagedCollectionView
        Implements IEnumerable
        Public Sub New(source As IEnumerable)
        End Sub

        Public Function GetEnumerator() As IEnumerator Implements IEnumerable.GetEnumerator
            Return Nothing
        End Function
    End Class

    Public Partial Class FeaturesSourceAndPagedSource
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Example1Method()
            ' >> raddatapager-features-source-and-paged-source-block_1-vb
            Dim itemsSource As IEnumerable = Enumerable.Range(0, 1000)
            Dim pagedSource = New PagedCollectionView(itemsSource)
            Me.radDataPager.Source = pagedSource
            Me.itemsControl.ItemsSource = pagedSource
            ' << raddatapager-features-source-and-paged-source-block_1-vb
        End Sub

        Private Sub Example2Method()
            ' >> raddatapager-features-source-and-paged-source-block_2-vb
            Dim itemsSource As IEnumerable = Enumerable.Range(0, 1000)
            Dim pagedSource = New QueryableCollectionView(itemsSource)
            Me.radDataPager.Source = pagedSource
            Me.itemsControl.ItemsSource = pagedSource
            ' << raddatapager-features-source-and-paged-source-block_2-vb
        End Sub
    End Class
End Namespace
