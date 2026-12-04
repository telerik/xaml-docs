Imports System
Imports System.Collections.ObjectModel
Imports System.ComponentModel
Imports System.Windows
Imports System.Windows.Data
Imports Telerik.Windows.Controls.AutoSuggestBox

Namespace WpfApplication.SamplesCS.AutoSuggestBox.FeaturesGrouping
    Public Partial Class MainWindow
        Inherits Window


        ' >> radautosuggestbox-features-grouping-example_2_create_model_for_the_items-vb
        Public Class SuggestionInfo
            Public Property Name As String
            Public Property GroupKey As String
        End Class
        ' << radautosuggestbox-features-grouping-example_2_create_model_for_the_items-vb

        ' >> radautosuggestbox-features-grouping-example_3_populate_the_itemssource_with_icollectionview_object_and_prepare_a_filter-vb
        Public Sub New()
            Me.InitializeComponent()

            Dim source = New ObservableCollection(Of SuggestionInfo)()
            For i = 0 To 2
                Dim currentGroup As String = "G" & i.ToString()
                For k = 0 To 3
                    source.Add(New SuggestionInfo() With {
                        .Name = "Item " & k.ToString(),
                        .GroupKey = currentGroup
                    })
                Next
            Next

            Dim collectionView = CollectionViewSource.GetDefaultView(source)
            collectionView.GroupDescriptions.Add(New PropertyGroupDescription("GroupKey"))
            collectionView.Filter = New Predicate(Of Object)(AddressOf FilterItem)
            Me.radAutoSuggestBox.ItemsSource = collectionView
        End Sub

        Public Function FilterItem(value As Object) As Boolean
            Return CType(value, SuggestionInfo).Name.ToLowerInvariant().Contains(Me.radAutoSuggestBox.Text.ToLowerInvariant())
        End Function
        ' << radautosuggestbox-features-grouping-example_3_populate_the_itemssource_with_icollectionview_object_and_prepare_a_filter-vb

        ' >> radautosuggestbox-features-grouping-example_4_trigger_the_icollectionview_filtering_on_textchanged-vb
        Private Sub RadAutoSuggestBox_TextChanged(sender As Object, e As TextChangedEventArgs)
            If e.Reason = TextChangeReason.UserInput Then
                Dim collectionView = CType(Me.radAutoSuggestBox.ItemsSource, ICollectionView)
                collectionView.Refresh()
            End If
        End Sub
        ' << radautosuggestbox-features-grouping-example_4_trigger_the_icollectionview_filtering_on_textchanged-vb
    End Class
End Namespace
