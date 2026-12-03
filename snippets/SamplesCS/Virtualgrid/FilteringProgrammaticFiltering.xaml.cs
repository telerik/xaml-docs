using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Data;
using Telerik.Windows.Data;
using Telerik.Windows.Controls.VirtualGrid;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class FilteringProgrammaticFiltering : Window
    {
        private RadVirtualGrid VirtualGrid = new RadVirtualGrid();
        private IEnumerable<Club> clubsSource = Club.GetClubs();

        public FilteringProgrammaticFiltering()
        {
            this.InitializeComponent();
        }

        // >> radvirtualgrid-filtering-programmatic-filtering-block_1-cs
        private void VirtualGrid_DataMemberNeeded(object sender, DataMemberEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                e.IsFilterable = true;
                e.DataType = typeof(string);
                e.MemberName = "Name";
            }
        }
        // << radvirtualgrid-filtering-programmatic-filtering-block_1-cs

        // >> radvirtualgrid-filtering-programmatic-filtering-block_2-cs
        private void VirtualGrid_DistinctValuesLoading(object sender, DistinctValuesLoadingEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                e.ItemsSource = new List<string>() { "Chelsea", "Liverpool", "Arsenal" };
            }
        }
        // << radvirtualgrid-filtering-programmatic-filtering-block_2-cs

        // >> radvirtualgrid-filtering-programmatic-filtering-block_3-cs
        private void VirtualGrid_FilterOperatorsLoading(object sender, FilterOperatorsLoadingEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                e.DefaultOperator1 = Telerik.Windows.Data.FilterOperator.Contains;
                e.DefaultOperator2 = Telerik.Windows.Data.FilterOperator.DoesNotContain;
            }
        }
        // << radvirtualgrid-filtering-programmatic-filtering-block_3-cs

        // >> radvirtualgrid-filtering-programmatic-filtering-block_4-cs
        private void VirtualGrid_FieldFilterEditorCreated(object sender, FieldFilterEditorCreatedEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                var editor = new RadWatermarkTextBox();
                editor.WatermarkContent = "Enter value";

                Binding editorBinding = new Binding("Value") { UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged };
                BindingOperations.SetBinding(editor, RadWatermarkTextBox.TextProperty, editorBinding);

                e.Editor = editor;
            }
        }
        // << radvirtualgrid-filtering-programmatic-filtering-block_4-cs

        // >> radvirtualgrid-filtering-programmatic-filtering-block_5-cs
        private void VirtualGrid_FilterDescriptorsPreparing(object sender, Telerik.Windows.Controls.VirtualGrid.FilteringEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                e.Cancel = true;
            }
        }
        // << radvirtualgrid-filtering-programmatic-filtering-block_5-cs

        // >> radvirtualgrid-filtering-programmatic-filtering-block_6-cs
        private void VirtualGrid_FilterDescriptorsPrepared(object sender, FilteredEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                CompositeFilterDescriptorCollection compositeFilterDescriptorCollection = new CompositeFilterDescriptorCollection();
                compositeFilterDescriptorCollection.Add(e.ColumnFilterDescriptor);
                var clubs = clubsSource.AsQueryable().Where(compositeFilterDescriptorCollection).ToIList();
                this.VirtualGrid.InitialRowCount = clubs.Count;
            }
        }
        // << radvirtualgrid-filtering-programmatic-filtering-block_6-cs

    }
}