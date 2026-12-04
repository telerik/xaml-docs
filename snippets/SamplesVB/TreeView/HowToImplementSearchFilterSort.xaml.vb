Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls
Imports System.Collections.ObjectModel
Imports System.Linq

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToImplementSearchFilterSort
        Inherits Window
        Private radTreeView As RadTreeView
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private searchTextBox As TextBox
        Friend Class Category
            Public Property Name As String
            Public Property Path As String
            Public Property Products As ObservableCollection(Of Product)
        End Class
        Friend Class Product
            Public Property Name As String
            Public Property Path As String
        End Class
        Private isFiltered As Boolean

        ' >> radtreeview-how-to-implement-search-filter-sort-block_2-vb
        'the RadTreeView.ItemsSource collection is traversed to find an item by a provided name 
        Private searchText As String = Nothing
        Private Sub Search(sender As Object, e As RoutedEventArgs)
            If Not String.IsNullOrEmpty(searchTextBox.Text) Then
                searchText = searchTextBox.Text.ToLower()
                For Each category As Category In radTreeView.ItemsSource
                    If category.Name.ToLower().Contains(searchText) Then
                        Dim item = radTreeView.GetItemByPath(category.Path)
                        item.BringIntoView()
                        item.IsSelected = True
                        Return
                    End If
                    For Each product In category.Products
                        If product.Name.ToLower().Contains(searchText) Then
                            Dim item = radTreeView.GetItemByPath(category.Path & "\" & product.Path)
                            item.BringIntoView()
                            item.IsSelected = True
                            Return
                        End If
                    Next
                Next
            End If
            isFiltered = False
        End Sub
        ' << radtreeview-how-to-implement-search-filter-sort-block_2-vb
        Private filterTextBox As TextBox
        Friend Class SampleDataSource
            Inherits ObservableCollection(Of Category)
        End Class

        ' >> radtreeview-how-to-implement-search-filter-sort-block_4-vb
        'the SampleDataSource collection is dynamically filtered to display only those items matching the filter criteria   
        Private filterText As String = Nothing
        Private Sub filterTextBox_TextChanged(sender As Object, e As TextChangedEventArgs)
            If Not String.IsNullOrEmpty(filterTextBox.Text) Then
                filterText = If(Equals(filterTextBox.Text, " Enter product name"), "", filterTextBox.Text)
                radTreeView.ItemsSource = FilterCollection(New SampleDataSource(), filterText)
            Else
                radTreeView.ItemsSource = New SampleDataSource()
                filterText = Nothing
            End If
            isFiltered = True
        End Sub

        'this method filters a business collection   
        Private Function FilterCollection(collection As ObservableCollection(Of Category), filterText As String) As ObservableCollection(Of Category)
            For Each category In collection
                category.Products = New ObservableCollection(Of Product)(category.Products.Where(Function(p) p.Name.ToLower().Contains(filterText)))
            Next
            Return New ObservableCollection(Of Category)(collection.Where(Function(cat) (cat.Name.ToLower().Contains(filterText) AndAlso cat.Products.Count = 0) OrElse cat.Products.Count > 0))
        End Function
        ' << radtreeview-how-to-implement-search-filter-sort-block_4-vb
        Private sortingComboBox As RadComboBox
        ' >> radtreeview-how-to-implement-search-filter-sort-block_6-vb
        'When the Sorting ComboBox selection is changed, the SampleDataSource collection is sorted accordingly        
        Private Sub sortingComboBox_SelectionChanged(sender As Object, e As SelectionChangedEventArgs)
            If TryCast(sortingComboBox.SelectedItem, RadComboBoxItem).Content.Equals("Category name") Then
                If Not Equals(filterText, Nothing) Then
                    radTreeView.ItemsSource = FilterCollection(New SampleDataSource(), filterText).OrderBy(Function(c) c.Name)
                Else
                    radTreeView.ItemsSource = New SampleDataSource().OrderBy(Function(c) c.Name)
                End If
            Else
                If Not Equals(filterText, Nothing) Then
                    radTreeView.ItemsSource = FilterCollection(New SampleDataSource(), filterText).OrderBy(Function(c) c.Products.Count)
                Else
                    radTreeView.ItemsSource = New SampleDataSource().OrderBy(Function(c) c.Products.Count)
                End If
            End If
            isFiltered = False
        End Sub
        ' << radtreeview-how-to-implement-search-filter-sort-block_6-vb

    End Class
End Namespace
