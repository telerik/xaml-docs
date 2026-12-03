using System.Linq;
using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.GridView;
using Telerik.Windows.Controls.GridView.SearchPanel;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FeaturesSearchAsYouType : Window
    {
        private RadGridView GridView;
        private RadGridView gridView;
        private RadGridView RadGridView;

        public FeaturesSearchAsYouType()
        {
            this.InitializeComponent();

            // >> radgridview-features-search-as-you-type-collapse_the_close_button_in_code_behind-cs
            this.GridView.SearchPanelCloseButtonVisibility = Visibility.Collapsed;
            // << radgridview-features-search-as-you-type-collapse_the_close_button_in_code_behind-cs

            // >> radgridview-features-search-as-you-type-executing_the_search_commands_in_code-cs
            // search by text
            string searchText = "search text";
            var searchByTextCommand = (RoutedUICommand)RadGridViewCommands.SearchByText;
            searchByTextCommand.Execute(searchText, this.gridView);

            // open the search panel
            var searchCommand = (RoutedUICommand)RadGridViewCommands.Search;
            searchCommand.Execute(null, this.gridView);

            // close the search panel
            var closeSearchPanelCommand = (RoutedUICommand)RadGridViewCommands.CloseSearchPanel;
            closeSearchPanelCommand.Execute(null, this.gridView);
            // << radgridview-features-search-as-you-type-executing_the_search_commands_in_code-cs
        }



        // >> radgridview-features-search-as-you-type-clearing_search_criteria_on_searchpanelvisibilitychanged-cs
        private void RadGridView_SearchPanelVisibilityChanged(object sender, VisibilityChangedEventArgs e)
        {
            if (e.NewVisibility == Visibility.Collapsed)
            {
                var clearSearchValue = GridViewSearchPanelCommands.ClearSearchValue as RoutedUICommand;
                clearSearchValue.Execute(null, this.RadGridView.ChildrenOfType<GridViewSearchPanel>().FirstOrDefault());
            }
        }
        // << radgridview-features-search-as-you-type-clearing_search_criteria_on_searchpanelvisibilitychanged-cs

        // >> radgridview-features-search-as-you-type-stop_the_searching_based_on_a_condition-cs
        private void RadGridView_Searching(object sender, Telerik.Windows.Controls.GridView.GridViewSearchingEventArgs e)
        {
            if (e.SearchText.ToString() == "SomeText")
            {
                e.Cancel = true;
            }
        }
        // << radgridview-features-search-as-you-type-stop_the_searching_based_on_a_condition-cs

        // >> radgridview-features-search-as-you-type-setting_issearchwithaccentenabled_property-cs
        private void GridView_Loaded(object sender, RoutedEventArgs e)
        {
            var radGridView = (RadGridView)sender;

            radGridView.SearchStateManager.IsSearchWithAccentEnabled = true;
        }
        // << radgridview-features-search-as-you-type-setting_issearchwithaccentenabled_property-cs      
    }
}