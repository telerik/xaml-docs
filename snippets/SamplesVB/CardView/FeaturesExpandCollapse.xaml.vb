Imports System.Collections.ObjectModel
Imports System.Windows
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.CardView
    Public Partial Class FeaturesExpandCollapse
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radcardview-features-expand-collapse-example_1_expanding_and_collapsing_a_card-vb
            Dim itemsSource = CType(Me.cardView.ItemsSource, ObservableCollection(Of MyDataItem))
            Dim fistItem = itemsSource(0)

            Me.cardView.Expand(fistItem)

            Me.cardView.Collapse(fistItem)
            ' << radcardview-features-expand-collapse-example_1_expanding_and_collapsing_a_card-vb

            ' >> radcardview-features-expand-collapse-example_2_expanding_and_collapsing_a_group-vb
            Dim collectionView = CType(Me.cardView.ItemsSource, QueryableCollectionView)
            Dim firstGroup = collectionView.Groups(0)

            Me.cardView.Expand(firstGroup)

            Me.cardView.Collapse(firstGroup)
            ' << radcardview-features-expand-collapse-example_2_expanding_and_collapsing_a_group-vb

        End Sub


    End Class
    Friend Class MyDataItem
    End Class
End Namespace
