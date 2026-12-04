Imports System.Linq
Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.GridView
Imports Telerik.Windows.Controls.GridView.SearchPanel

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FeaturesSearchAsYouType
        Inherits Window
        Private GridView As RadGridView
        Private gridViewField As RadGridView
        Private RadGridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-features-search-as-you-type-collapse_the_close_button_in_code_behind-vb
            GridView.SearchPanelCloseButtonVisibility = Visibility.Collapsed
            ' << radgridview-features-search-as-you-type-collapse_the_close_button_in_code_behind-vb

            ' >> radgridview-features-search-as-you-type-executing_the_search_commands_in_code-vb
            ' search by text
            Dim searchText = "search text"
            Dim searchByTextCommand = CType(RadGridViewCommands.SearchByText, RoutedUICommand)
            searchByTextCommand.Execute(searchText, gridViewField)

            ' open the search panel
            Dim searchCommand = CType(RadGridViewCommands.Search, RoutedUICommand)
            searchCommand.Execute(Nothing, gridViewField)

            ' close the search panel
            Dim closeSearchPanelCommand = CType(RadGridViewCommands.CloseSearchPanel, RoutedUICommand)
            closeSearchPanelCommand.Execute(Nothing, gridViewField)
            ' << radgridview-features-search-as-you-type-executing_the_search_commands_in_code-vb
        End Sub



        ' >> radgridview-features-search-as-you-type-clearing_search_criteria_on_searchpanelvisibilitychanged-vb
        Private Sub RadGridView_SearchPanelVisibilityChanged(sender As Object, e As VisibilityChangedEventArgs)
            If e.NewVisibility = Visibility.Collapsed Then
                Dim clearSearchValue = TryCast(GridViewSearchPanelCommands.ClearSearchValue, RoutedUICommand)
                clearSearchValue.Execute(Nothing, RadGridView.ChildrenOfType(Of GridViewSearchPanel)().FirstOrDefault())
            End If
        End Sub
        ' << radgridview-features-search-as-you-type-clearing_search_criteria_on_searchpanelvisibilitychanged-vb

        ' >> radgridview-features-search-as-you-type-stop_the_searching_based_on_a_condition-vb
        Private Sub RadGridView_Searching(sender As Object, e As GridViewSearchingEventArgs)
            If Equals(e.SearchText.ToString(), "SomeText") Then
                e.Cancel = True
            End If
        End Sub
        ' << radgridview-features-search-as-you-type-stop_the_searching_based_on_a_condition-vb

        ' >> radgridview-features-search-as-you-type-setting_issearchwithaccentenabled_property-vb
        Private Sub GridView_Loaded(sender As Object, e As RoutedEventArgs)
            Dim radGridView = CType(sender, RadGridView)

            radGridView.SearchStateManager.IsSearchWithAccentEnabled = True
        End Sub
        ' << radgridview-features-search-as-you-type-setting_issearchwithaccentenabled_property-vb      
    End Class
End Namespace
