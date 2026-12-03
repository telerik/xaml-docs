using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsHowToUseRadcontextmenuMvvm : Window
    {
        public ColumnsHowToUseRadcontextmenuMvvm()
        {
            this.InitializeComponent();
        }

        public class ViewModel
        {
            // >> radgridview-columns-how-to-use-radcontextmenu-mvvm-block_6-cs
            public ViewModel()
            {
                this.Items = LoadData();

                this.SortAscendingCommand = new DelegateCommand(OnSortAscending, CanSortAscending);
                this.SortDescendingCommand = new DelegateCommand(OnSortDescending, CanSortDescending);
                this.ClearSortCommand = new DelegateCommand(OnClearSort, CanClearSort);
                this.GroupbyCommand = new DelegateCommand(OnGroupby, CanGroupby);
                this.UngroupCommand = new DelegateCommand(OnUngroup, CanUngroup);
            }

            public DelegateCommand SortAscendingCommand { get; private set; }
            public DelegateCommand SortDescendingCommand { get; private set; }
            public DelegateCommand ClearSortCommand { get; private set; }
            public DelegateCommand GroupbyCommand { get; private set; }
            public DelegateCommand UngroupCommand { get; private set; }

            public IEnumerable Items
            {
                get;
                private set;
            }

            private static void Sort(GridViewHeaderCell cell, ListSortDirection sortDirection)
            {
                RadGridView grid = cell.Column.DataControl as RadGridView;
                ColumnSortDescriptor sd = (from d in grid.SortDescriptors.OfType<ColumnSortDescriptor>()
                                           where object.Equals(d.Column, cell.Column)
                                           select d).FirstOrDefault();

                if (sd != null)
                {
                    grid.SortDescriptors.Remove(sd);
                }

                ColumnSortDescriptor newDescriptor = new ColumnSortDescriptor();
                newDescriptor.Column = cell.Column;
                newDescriptor.SortDirection = sortDirection;

                grid.SortDescriptors.Add(newDescriptor);
            }

            private void OnSortAscending(object parameter)
            {
                GridViewHeaderCell cell = parameter as GridViewHeaderCell;
                if (cell != null && cell.Column != null && cell.Column.DataControl != null && cell.Column.SortingState != SortingState.Ascending)
                {
                    Sort(cell, ListSortDirection.Ascending);
                }
            }

            private bool CanSortAscending(object parameter)
            {
                GridViewHeaderCell cell = parameter as GridViewHeaderCell;
                if (cell != null && cell.Column != null && cell.Column.CanSort() && cell.Column.DataControl != null && cell.Column.SortingState != SortingState.Ascending)
                {
                    return true;
                }

                return false;
            }

            private void OnSortDescending(object parameter)
            {
                GridViewHeaderCell cell = parameter as GridViewHeaderCell;
                if (cell != null && cell.Column != null && cell.Column.CanSort() && cell.Column.DataControl != null && cell.Column.SortingState != SortingState.Descending)
                {
                    Sort(cell, ListSortDirection.Descending);
                }
            }

            private bool CanSortDescending(object parameter)
            {
                GridViewHeaderCell cell = parameter as GridViewHeaderCell;
                if (cell != null && cell.Column != null && cell.Column.CanSort() && cell.Column.DataControl != null && cell.Column.SortingState != SortingState.Descending)
                {
                    return true;
                }

                return false;
            }

            private void OnClearSort(object parameter)
            {
                GridViewHeaderCell cell = parameter as GridViewHeaderCell;
                if (cell != null && cell.Column != null && cell.Column.CanSort() && cell.Column.DataControl != null && cell.Column.SortingState != SortingState.None)
                {
                    RadGridView grid = cell.Column.DataControl as RadGridView;
                    ColumnSortDescriptor sd = (from d in grid.SortDescriptors.OfType<ColumnSortDescriptor>()
                                               where object.Equals(d.Column, cell.Column)
                                               select d).FirstOrDefault();

                    if (sd != null)
                    {
                        grid.SortDescriptors.Remove(sd);
                    }
                }
            }

            private bool CanClearSort(object parameter)
            {
                GridViewHeaderCell cell = parameter as GridViewHeaderCell;
                if (cell != null && cell.Column != null && cell.Column.CanSort() && cell.Column.DataControl != null && cell.Column.SortingState != SortingState.None)
                {
                    return true;
                }

                return false;
            }

            private void OnGroupby(object parameter)
            {
                GridViewHeaderCell cell = parameter as GridViewHeaderCell;
                if (cell != null && cell.Column != null && cell.Column.DataControl != null && cell.Column.CanGroup())
                {
                    RadGridView grid = cell.Column.DataControl as RadGridView;

                    ColumnGroupDescriptor gd = (from d in grid.GroupDescriptors.OfType<ColumnGroupDescriptor>()
                                                where object.Equals(d.Column, cell.Column)
                                                select d).FirstOrDefault();

                    if (gd == null)
                    {
                        ColumnGroupDescriptor newDescriptor = new ColumnGroupDescriptor();
                        newDescriptor.Column = cell.Column;
                        newDescriptor.SortDirection = ListSortDirection.Ascending;
                        grid.GroupDescriptors.Add(newDescriptor);
                    }
                }
            }

            private bool CanGroupby(object parameter)
            {
                GridViewHeaderCell cell = parameter as GridViewHeaderCell;
                if (cell != null && cell.Column != null && cell.Column.DataControl != null && cell.Column.CanGroup())
                {
                    RadGridView grid = cell.Column.DataControl as RadGridView;

                    ColumnGroupDescriptor gd = (from d in grid.GroupDescriptors.OfType<ColumnGroupDescriptor>()
                                                where object.Equals(d.Column, cell.Column)
                                                select d).FirstOrDefault();

                    if (gd == null)
                    {
                        return true;
                    }
                }

                return false;
            }

            private void OnUngroup(object parameter)
            {
                GridViewHeaderCell cell = parameter as GridViewHeaderCell;
                if (cell != null && cell.Column != null && cell.Column.DataControl != null && cell.Column.CanGroup())
                {
                    RadGridView grid = cell.Column.DataControl as RadGridView;

                    ColumnGroupDescriptor gd = (from d in grid.GroupDescriptors.OfType<ColumnGroupDescriptor>()
                                                where object.Equals(d.Column, cell.Column)
                                                select d).FirstOrDefault();

                    if (gd != null)
                    {
                        grid.GroupDescriptors.Remove(gd);
                    }
                }
            }

            private bool CanUngroup(object parameter)
            {
                GridViewHeaderCell cell = parameter as GridViewHeaderCell;
                if (cell != null && cell.Column != null && cell.Column.DataControl != null && cell.Column.CanGroup())
                {
                    RadGridView grid = cell.Column.DataControl as RadGridView;

                    ColumnGroupDescriptor gd = (from d in grid.GroupDescriptors.OfType<ColumnGroupDescriptor>()
                                                where object.Equals(d.Column, cell.Column)
                                                select d).FirstOrDefault();

                    if (gd != null)
                    {
                        return true;
                    }
                }

                return false;
            }

            private static List<Order> LoadData()
            {
                // return data
                return new List<Order>();
            }
        }
        // << radgridview-columns-how-to-use-radcontextmenu-mvvm-block_6-cs
        public class Order
        {
        }
    }

    // >> radgridview-columns-how-to-use-radcontextmenu-mvvm-block_4-cs
    [ContentProperty("ContextMenu")]
    public class RadContextMenuXamlHolder : INotifyPropertyChanged
    {
        private RadContextMenu contextMenu;
        public event PropertyChangedEventHandler PropertyChanged;

        public RadContextMenu ContextMenu
        {
            get
            {
                return this.contextMenu;
            }
            set
            {
                if (this.contextMenu != value)
                {
                    this.contextMenu = value;
                    this.RaisePropertyChanged("ContextMenu");
                }
            }
        }

        private void RaisePropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
    // << radgridview-columns-how-to-use-radcontextmenu-mvvm-block_4-cs

    // >> radgridview-columns-how-to-use-radcontextmenu-mvvm-block_5-cs
    public class ObjectToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return string.Format(System.Convert.ToString(parameter), value);
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    // << radgridview-columns-how-to-use-radcontextmenu-mvvm-block_5-cs
}