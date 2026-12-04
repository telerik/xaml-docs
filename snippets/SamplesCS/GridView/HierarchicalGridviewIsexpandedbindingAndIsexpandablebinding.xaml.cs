using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class HierarchicalGridviewIsexpandedbindingAndIsexpandablebinding : Window
    {
        public HierarchicalGridviewIsexpandedbindingAndIsexpandablebinding()
        {
            this.InitializeComponent();
        }

        // >> radgridview-hierarchical-gridview-isexpandedbinding-and-isexpandablebinding-example_1_defining_the_business_model-cs
        public class WarehouseItem
        {
            private bool isExpanded;
            private string name;

            public WarehouseItem(string name, bool isExpanded = true)
            {
                this.Name = name;
                this.IsExpanded = isExpanded;
                this.Items = new ObservableCollection<WarehouseItem>();
            }

            public string Name
            {
                get
                {
                    return this.name;
                }
                set
                {
                    this.name = value;
                }
            }

            public bool IsExpanded
            {
                get
                {
                    return this.isExpanded;
                }
                set
                {

                    this.isExpanded = value;

                }
            }

            [Display(AutoGenerateField = false)]
            public ObservableCollection<WarehouseItem> Items { get; set; }

        }
        // << radgridview-hierarchical-gridview-isexpandedbinding-and-isexpandablebinding-example_1_defining_the_business_model-cs

        // >> radgridview-hierarchical-gridview-isexpandedbinding-and-isexpandablebinding-example_2_create_sample_data-cs
        public class MyDataContext
        {
            ObservableCollection<WarehouseItem> warehouseData;
            public ObservableCollection<WarehouseItem> WarehouseData
            {
                get
                {
                    if (warehouseData == null)
                    {
                        warehouseData = new ObservableCollection<WarehouseItem>();
                        var drinks = new WarehouseItem("Drinks");
                        drinks.Items.Add(new WarehouseItem("Water"));
                        var tea = new WarehouseItem("Tea");
                        tea.Items.Add(new WarehouseItem("Black"));
                        tea.Items.Add(new WarehouseItem("Green"));
                        drinks.Items.Add(tea);
                        drinks.Items.Add(new WarehouseItem("Coffee"));
                        warehouseData.Add(drinks);

                        var vegetables = new WarehouseItem("Vegetables");
                        vegetables.Items.Add(new WarehouseItem("Tomato"));
                        vegetables.Items.Add(new WarehouseItem("Carrot"));
                        vegetables.Items.Add(new WarehouseItem("Onion"));
                        warehouseData.Add(vegetables);

                        var fruits = new WarehouseItem("Fruits");
                        fruits.Items.Add(new WarehouseItem("Cherry"));
                        fruits.Items.Add(new WarehouseItem("Apple"));
                        fruits.Items.Add(new WarehouseItem("Melon"));
                        warehouseData.Add(fruits);
                    }

                    return warehouseData;
                }
            }
        }
        // << radgridview-hierarchical-gridview-isexpandedbinding-and-isexpandablebinding-example_2_create_sample_data-cs
    }
}