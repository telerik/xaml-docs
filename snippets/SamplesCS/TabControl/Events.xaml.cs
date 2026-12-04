using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Linq;

namespace WpfApplication.SamplesCS.TabControl
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        // >> radtabcontrol-events-block_1-cs
        private void TabControl_PreviewTabClosed(object sender, Telerik.Windows.Controls.PreviewTabChangedEventArgs e)
        {
            if (e.TabItem.Header.ToString() == "Tab 1")
            {
                e.Cancel = true;
            }
        }
        // << radtabcontrol-events-block_1-cs

        // >> radtabcontrol-events-block_3-cs
        private void RadTabControl_PreviewTabUnpinned(object sender, Telerik.Windows.Controls.PreviewTabChangedEventArgs e)
        {
            MessageBox.Show($"{e.TabItem.Header} is about to be unpinned.");
        }
        // << radtabcontrol-events-block_3-cs

        // >> radtabcontrol-events-block_5-cs
        private void RadTabControl_PreviewTabPinned(object sender, Telerik.Windows.Controls.PreviewTabChangedEventArgs e)
        {
            e.Cancel = true;
        }
        // << radtabcontrol-events-block_5-cs

        // >> radtabcontrol-events-block_7-cs
        private void RadTabControl_DropDownOpened(object sender, DropDownEventArgs e)
        {
            List<string> dropDownItems = e.DropDownItemsSource.Cast<string>().ToList<string>();
            dropDownItems.Add("New DropDown Item.");
            e.DropDownItemsSource = dropDownItems;
        }
        // << radtabcontrol-events-block_7-cs

    }
}