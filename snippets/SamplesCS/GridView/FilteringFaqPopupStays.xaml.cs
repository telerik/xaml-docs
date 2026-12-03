using System.Linq;
using System.Windows;
using System.Windows.Controls.Primitives;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FilteringFaqPopupStays : Window
    {
        private RadGridView radGridView;

        public FilteringFaqPopupStays()
        {
            this.InitializeComponent();

            // >> radgridview-filtering-faq-popup-stays-example_1_closing_the_filtering_popup_from_the_deactivated_event-cs
            var FilterDialogs = this.radGridView.ChildrenOfType<Popup>().Where(p => p.Name == "PART_DropDownPopup");
            if (FilterDialogs != null)
            {
                foreach (Popup FilterDialog in FilterDialogs)
                {
                    if (FilterDialog.IsOpen)
                        FilterDialog.IsOpen = false;
                }
            }
            // << radgridview-filtering-faq-popup-stays-example_1_closing_the_filtering_popup_from_the_deactivated_event-cs
        }
    }       
}