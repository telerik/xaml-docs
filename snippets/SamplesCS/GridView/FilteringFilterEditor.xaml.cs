using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Controls.Data.DataFilter;
using System.ComponentModel;
using System.Linq;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FilteringFilterEditor : Window
    {
        private RadGridView gridView;

        public FilteringFilterEditor()
        {
            this.InitializeComponent();

            // >> radgridview-filtering-filter-editor-executing_the_radgridviewcommands_togglefiltereditor_command-cs
            this.gridView.PendingCommands.Add(RadGridViewCommands.ToggleFilterEditor);
            this.gridView.ExecutePendingCommand();
            // << radgridview-filtering-filter-editor-executing_the_radgridviewcommands_togglefiltereditor_command-cs
        }

        // >> radgridview-filtering-filter-editor-defining_a_handler_property_in_a_view_model-xaml
        public EventHandler<Telerik.Windows.Controls.Data.DataFilter.FilterOperatorsLoadingEventArgs> MyEditorCreatedHandler { get; set; }
        // << radgridview-filtering-filter-editor-defining_a_handler_property_in_a_view_model-xaml

        // >> radgridview-filtering-filter-editor-assigning_the_handler_objects_in_code_behind-cs
        private void RadGridView_Loaded(object sender, RoutedEventArgs e)
        {
            var gridView = (RadGridView)sender;
            var dataFilterView = gridView.FindChildByType<RadDataFilterView>();
            dataFilterView.FilterOperatorsLoadingHandler = new EventHandler<Telerik.Windows.Controls.Data.DataFilter.FilterOperatorsLoadingEventArgs>(OnFilterOperatorsLoading);
            dataFilterView.EditorCreatedHandler = new EventHandler<Telerik.Windows.Controls.Data.DataFilter.EditorCreatedEventArgs>(OnEditorCreated);
            dataFilterView.AutoGeneratingItemPropertyDefinitionHandler = new EventHandler<Telerik.Windows.Controls.Data.DataFilter.DataFilterAutoGeneratingItemPropertyDefinitionEventArgs>(OnAutoGeneratingItemPropertyDefinition);
        }
        // << radgridview-filtering-filter-editor-assigning_the_handler_objects_in_code_behind-cs

        // >> radgridview-filtering-filter-editor-defining_event_handlers-cs
        private void OnAutoGeneratingItemPropertyDefinition(object? sender, DataFilterAutoGeneratingItemPropertyDefinitionEventArgs e)
        {
            if (e.ItemPropertyDefinition.PropertyType == typeof(DateTime))
            {
                e.Cancel = true;
            }
        }

        private void OnEditorCreated(object? sender, Telerik.Windows.Controls.Data.DataFilter.EditorCreatedEventArgs e)
        {
            if (e.ItemPropertyDefinition.PropertyName == "MyTitlesCollection")
            {
                var editor = (RadComboBox)e.Editor;
                //editor.ItemsSource = this.GetMyCustomTitlesCollection();
            }
        }

        private void OnFilterOperatorsLoading(object? sender, Telerik.Windows.Controls.Data.DataFilter.FilterOperatorsLoadingEventArgs e)
        {
            if (e.ItemPropertyDefinition.PropertyType == typeof(double))
            {
                e.AvailableOperators.RemoveAt(2);
                e.DefaultOperator = Telerik.Windows.Data.FilterOperator.IsEqualTo;
            }

        }
        // << radgridview-filtering-filter-editor-defining_event_handlers-cs

        private class DummyClub : ViewModelBase
        {
            private DateTime established;

            // >> radgridview-filtering-filter-editor-using_the_displayname_attribute-cs
            [DisplayName("Est.")]
            public DateTime Established
            {
                get { return this.established; }
                set
                {
                    if (value != this.established)
                    {
                        this.established = value;
                        this.OnPropertyChanged("Established");
                    }
                }
            }
            // << radgridview-filtering-filter-editor-using_the_displayname_attribute-cs
        }

        // >> radgridview-filtering-filter-editor-using_the_autogeneratingitempropertydefinitionhandler_to_synchronize_the_field_display_name_in_the_raddatafiler_with_the_header_of_the_gridviewcolumn-cs
        private void OnAutoGeneratingPropertyDefinition(object sender, DataFilterAutoGeneratingItemPropertyDefinitionEventArgs e)
        {
            if (e.ItemPropertyDefinition.PropertyName == "MyProperty")
            {
                var column = this.gridView.Columns.OfType<GridViewBoundColumnBase>().FirstOrDefault(c => c.DataMemberBinding.Path.Path == e.ItemPropertyDefinition.PropertyName);
                e.ItemPropertyDefinition.DisplayName = column.Header.ToString();
            }
        }
        // << radgridview-filtering-filter-editor-using_the_autogeneratingitempropertydefinitionhandler_to_synchronize_the_field_display_name_in_the_raddatafiler_with_the_header_of_the_gridviewcolumn-cs
    }
}