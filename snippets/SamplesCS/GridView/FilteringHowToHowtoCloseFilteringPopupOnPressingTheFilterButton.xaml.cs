using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.GridView;
using System.Windows.Controls.Primitives;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FilteringHowToHowtoCloseFilteringPopupOnPressingTheFilterButton : Window
    {
        public FilteringHowToHowtoCloseFilteringPopupOnPressingTheFilterButton()
        {
            this.InitializeComponent();
            // >> radgridview-filtering-how-to-howto-close-filtering-popup-on-pressing-the-filter-button-example_2_apply_the_custom_filter_to_the_column-cs
            this.radGridView.Columns["Name"].FilteringControl = new MyFilteringControl(this.radGridView.Columns["Name"]);
            // << radgridview-filtering-how-to-howto-close-filtering-popup-on-pressing-the-filter-button-example_2_apply_the_custom_filter_to_the_column-cs
        }
    }

    // >> radgridview-filtering-how-to-howto-close-filtering-popup-on-pressing-the-filter-button-example_1_overriding_onapplyfilter_method-cs
    public class MyFilteringControl : FilteringControl
    {
        public MyFilteringControl(Telerik.Windows.Controls.GridViewColumn column) : base(column)
        {
        }
        protected override void OnApplyFilter()
        {
            base.OnApplyFilter();

            var popup = this.ParentOfType<Popup>();
            if (popup != null)
            {
                popup.IsOpen = false;
            }
        }
    }
    // << radgridview-filtering-how-to-howto-close-filtering-popup-on-pressing-the-filter-button-example_1_overriding_onapplyfilter_method-cs
}