using Telerik.Windows.Controls;
using Telerik.Windows.Data;
using System.Collections;
using System.Linq;
using System.Windows;

namespace WpfApplication.SamplesCS.DataPager
{
    public class PagedCollectionView : IEnumerable
    {
        public PagedCollectionView(IEnumerable source)
        {
        }

        public IEnumerator GetEnumerator()
        {
            return null;
        }
    }

    public partial class FeaturesSourceAndPagedSource : Window
    {
        public FeaturesSourceAndPagedSource()
        {
            this.InitializeComponent();
        }

        private void Example1Method()
        {
            // >> raddatapager-features-source-and-paged-source-block_1-cs
            IEnumerable itemsSource = Enumerable.Range(0, 1000);
            var pagedSource = new PagedCollectionView(itemsSource);
            this.radDataPager.Source = pagedSource;
            this.itemsControl.ItemsSource = pagedSource;
            // << raddatapager-features-source-and-paged-source-block_1-cs
        }

        private void Example2Method()
        {
            // >> raddatapager-features-source-and-paged-source-block_2-cs
            IEnumerable itemsSource = Enumerable.Range(0, 1000);
            var pagedSource = new QueryableCollectionView(itemsSource);
            this.radDataPager.Source = pagedSource;
            this.itemsControl.ItemsSource = pagedSource;
            // << raddatapager-features-source-and-paged-source-block_2-cs
        }
    }
}