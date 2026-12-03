using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Linq;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class SortingCustom : Window
    {
        public class Employee
        {
            public string Id { get; set; }
        }

        private RadGridView radGridView;

        public SortingCustom()
        {
            this.InitializeComponent();
            // >> radgridview-sorting-custom-block_1-cs
            this.radGridView.Sorting += this.radGridView_Sorting;
            // << radgridview-sorting-custom-block_1-cs

        }

        // >> radgridview-sorting-custom-block_2-cs
        private void radGridView_Sorting(object sender, GridViewSortingEventArgs e)
        {
            //Gets the value of the ItemsSource property as IEnumerable.
            IEnumerable<Employee> employees = e.DataControl.ItemsSource as IEnumerable<Employee>;
            //Checks if the value of the collection is null.
            if (employees == null)
            {
                e.Cancel = true;
                return;
            }
        }
        // << radgridview-sorting-custom-block_2-cs

        private void radGridView_Sorting2(object sender, GridViewSortingEventArgs e)
        {
            // >> radgridview-sorting-custom-block_3-cs
            //If the sorting state is none, sort the items ascending.
            if (e.OldSortingState == SortingState.None)
            {
                e.NewSortingState = SortingState.Ascending;
            }
            //If the sorting state is ascending, sort the items descending.
            else if (e.OldSortingState == SortingState.Ascending)
            {
                e.NewSortingState = SortingState.Descending;
            }
            //If the sorting state is descending, apply default sorting to the items.
            else
            {
                e.NewSortingState = SortingState.None;
            }
        }
        // << radgridview-sorting-custom-block_3-cs

        private void radGridView_Sorting3(object sender, GridViewSortingEventArgs e)
        {
            IQueryable<Employee> employees = new List<Employee>().AsQueryable();

            // >> radgridview-sorting-custom-block_4-cs
            //Via the SortPropertyName value get 
            //the value of the property to sort your data by.
            employees = employees.OrderBy(employee => employee.GetType()
                                                  .GetProperty((e.Column as GridViewDataColumn).GetDataMemberName())
                                                  .GetValue(employee, null));
            // << radgridview-sorting-custom-block_4-cs

            // >> radgridview-sorting-custom-block_5-cs
            e.DataControl.ItemsSource = employees.ToList();
            e.Cancel = true;
            // << radgridview-sorting-custom-block_5-cs
        }

        // >> radgridview-sorting-custom-block_6-cs
        private void CustomSortingGrid_Sorting(object sender, GridViewSortingEventArgs e)
        {
            //Gets the value of the ItemsSource property as IEnumerable.
            IEnumerable<Employee> employees = e.DataControl.ItemsSource as IEnumerable<Employee>;
            //Checks if the value of the collection is null.
            if (employees == null)
            {
                e.Cancel = true;
                return;
            }
            //If the sorting state is none, sort the items ascending.
            if (e.OldSortingState == SortingState.None)
            {
                e.NewSortingState = SortingState.Ascending;
                employees = employees.OrderBy(employee => employee.GetType()
                                                                  .GetProperty((e.Column as GridViewDataColumn).GetDataMemberName())
                                                                  .GetValue(employee, null));
            }
            //If the sorting state is ascending, sort the items descending.
            else if (e.OldSortingState == SortingState.Ascending)
            {
                e.NewSortingState = SortingState.Descending;
                employees = employees.OrderByDescending(employee => employee.GetType()
                                                                   .GetProperty((e.Column as GridViewDataColumn).GetDataMemberName())
                                                                   .GetValue(employee, null));
            }
            //If the sorting state is descending, apply default sorting to the items.
            else
            {
                e.NewSortingState = SortingState.None;
                employees = employees.OrderBy(employee => employee.Id);
            }
            //Set the sorted collection as source of the RadGridView
            e.DataControl.ItemsSource = employees.ToList();
            e.Cancel = true;
        }
        // << radgridview-sorting-custom-block_6-cs
    }
}