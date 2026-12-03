using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Documents;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsHowToHyperlinkColumnClickEvent : Window
    {
        public ColumnsHowToHyperlinkColumnClickEvent()
        {
            this.InitializeComponent();
        }

        // >> radgridview-columns-how-to-hyperlink-column-click-event-subscribe_to_click_event_in_gridviewhyperlinkcolumn-cs
        public void SubscribeToHyperlinkClickEvent()
        {
            this.AddHandler(Hyperlink.ClickEvent, new RoutedEventHandler(HyperlinkClicked));
        }

        private void HyperlinkClicked(object sender, RoutedEventArgs e)
        {
            Hyperlink hyperLink = e.OriginalSource as Hyperlink;
            MessageBox.Show(hyperLink.NavigateUri.ToString());
        }
        // << radgridview-columns-how-to-hyperlink-column-click-event-subscribe_to_click_event_in_gridviewhyperlinkcolumn-cs

        // >> radgridview-columns-how-to-hyperlink-column-click-event-handle_the_mouseleftbuttonup_event-cs
        private void TextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var teamName = (e.Source as TextBlock).Text;
            MessageBox.Show(teamName);
        }
        // << radgridview-columns-how-to-hyperlink-column-click-event-handle_the_mouseleftbuttonup_event-cs
    }
}