using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsColumntypesExpressionColumn : Window
    {
        public ColumnsColumntypesExpressionColumn()
        {
            this.InitializeComponent();

            // >> radgridview-columns-columntypes-expression-column-example_4_set_expression_for_gridviewexpressioncolumn_in_code-cs
            Expression<Func<Product, double>> expression = prod => prod.UnitPrice * prod.UnitsInStock;
            GridViewExpressionColumn column = this.GridView.Columns.OfType<GridViewExpressionColumn>().First();
            column.Expression = expression;
            // << radgridview-columns-columntypes-expression-column-example_4_set_expression_for_gridviewexpressioncolumn_in_code-cs
        }

        // >> radgridview-columns-columntypes-expression-column-example_1_the_product_class-cs
        public class Product
        {
            public int ProductID { get; set; }
            public string ProductName { get; set; }
            public int UnitPrice { get; set; }
            public int UnitsInStock { get; set; }
        }
        // << radgridview-columns-columntypes-expression-column-example_1_the_product_class-cs

        // >> radgridview-columns-columntypes-expression-column-example_2_the_viewmodel-cs
        public class MainViewModel : ViewModelBase
        {
            private ObservableCollection<Product> products;

            public ObservableCollection<Product> Products
            {
                get
                {
                    if (this.products == null)
                    {
                        this.products = new ObservableCollection<Product>();
                        for (int i = 1; i <= 5; i++)
                        {
                            this.products.Add(new Product() { ProductID = i, ProductName = "Product " + i, UnitPrice = i * 10, UnitsInStock = i });
                        }
                    }

                    return this.products;
                }
            }
        }
        // << radgridview-columns-columntypes-expression-column-example_2_the_viewmodel-cs

      
    }
}