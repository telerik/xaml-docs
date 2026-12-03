using Telerik.Windows.Controls;
using System.Windows;
using System.ComponentModel;
using System.Windows.Media;
using Telerik.Windows.Controls.GridView;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class RowDetailsHowToDisplayWindow : Window
    {
        private RadWindow window;
        private RadGridView clubsGrid;
        private RadGridView gridView;
        private Grid LayoutRoot;

        public RowDetailsHowToDisplayWindow()
        {
            this.InitializeComponent();
        }

        // >> radgridview-row-details-how-to-display-window-example_1_creating_a_radwindow_and_setting_a_detailspresenter_as_its_content-cs
        private void Grid_Loaded(object sender, RoutedEventArgs e)
        {
            this.window = new RadWindow();
            this.window.Content = new DetailsPresenter()
            {
                // Link the external details presenter to our RadGridView.
                DetailsProvider = this.clubsGrid.RowDetailsProvider
            };
            this.window.WindowStartupLocation = WindowStartupLocation.Manual;
            this.window.Header = "Row Details";
            this.window.ResizeMode = ResizeMode.NoResize;
            this.gridView.RowDetailsProvider.PropertyChanged += this.OnRowDetailsProviderPropertyChanged;
        }
        // << radgridview-row-details-how-to-display-window-example_1_creating_a_radwindow_and_setting_a_detailspresenter_as_its_content-cs

        // >> radgridview-row-details-how-to-display-window-example_2_the_idetailsprovider_interface-cs
        public interface IDetailsProvider : INotifyPropertyChanged
        {
            DataTemplate Template { get; }
            Visibility Visibility { get; }
            object DataContext { get; }
            //Rest of the code is omitted
        }
        // << radgridview-row-details-how-to-display-window-example_2_the_idetailsprovider_interface-cs

        // >> radgridview-row-details-how-to-display-window-example_3_handling_the_propertychanged_event-cs
        private void OnRowDetailsProviderPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "DataContext")
            {
                // This indicates that selection has changed in RadGridView.
                var currentItem = this.clubsGrid.RowDetailsProvider.DataContext;
                if (currentItem != null)
                {
                    // A row is selected.
                    var row = this.gridView.ItemContainerGenerator.ContainerFromItem(currentItem) as GridViewRow;
                    Point newLocation = this.CalculateWindowLocation(row);
                    // Show the window next to the row on the right
                    this.window.Left = newLocation.X;
                    this.window.Top = newLocation.Y;
                    this.window.Show();
                }
                else
                {
                    // There is no selection.
                    this.window.Close();
                }
            }
        }

        private Point CalculateWindowLocation(GridViewRow row)
        {
            var lastCell = row.Cells[row.Cells.Count - 1];
            GeneralTransform generalTransform = lastCell.TransformToVisual(this.LayoutRoot);
            return generalTransform.Transform(new Point(lastCell.ActualWidth + 10, 0));
        }
        // << radgridview-row-details-how-to-display-window-example_3_handling_the_propertychanged_event-cs
    }
}