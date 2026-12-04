using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.ComponentModel;

namespace WpfApplication.SamplesCS.DataServiceDataSource
{
    public class PageChangingEventArgs : CancelEventArgs
    {
        public int NewPageIndex { get; set; }
    }

    public partial class PagingProgrammaticPaging : Window
    {
        public PagingProgrammaticPaging()
        {
            this.InitializeComponent();
        }

        // >> raddataservicedatasource-paging-programmatic-paging-example_1_the_ipagedcollectionview_interface-cs
        public interface IPagedCollectionView
        {
            bool CanChangePage { get; }
            bool IsPageChanging { get; }
            int ItemCount { get; }
            int PageIndex { get; }
            int PageSize { get; set; }
            int TotalItemCount { get; }

            event EventHandler<EventArgs> PageChanged;
            event EventHandler<PageChangingEventArgs> PageChanging;

            bool MoveToFirstPage();
            bool MoveToLastPage();
            bool MoveToNextPage();
            bool MoveToPage(int pageIndex);
            bool MoveToPreviousPage();
        }
        // << raddataservicedatasource-paging-programmatic-paging-example_1_the_ipagedcollectionview_interface-cs

        // >> raddataservicedatasource-paging-programmatic-paging-example_2_moving_to_the_last_page-cs
        private void MoveToLastPage(RadDataServiceDataSource dataSource)
        {
            dataSource.DataView.MoveToLastPage();
        }
        // << raddataservicedatasource-paging-programmatic-paging-example_2_moving_to_the_last_page-cs
    }
}