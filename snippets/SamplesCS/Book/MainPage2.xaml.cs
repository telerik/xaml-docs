using System.Windows.Controls;
using Telerik.Windows.Controls;

namespace SamplesCS.Book
{
    /// <summary>
    /// Interaction logic for MainPage2.xaml
    /// </summary>
    // >> radbook-features-events-block_2-cs
    public partial class MainPage2 : UserControl
    {
        public MainPage2()
        {
            InitializeComponent();
        }
        private void RadBook_FoldActivated(object sender, Telerik.Windows.Controls.FoldEventArgs e)
        {
            FoldPosition position = e.Position;
        }
        private void RadBook1_FoldDeactivated(object sender, Telerik.Windows.Controls.FoldEventArgs e)
        {
        }
        private void RadBook1_PageChanged(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {
            int currentPage = radBook1.RightPageIndex;
        }
        private void RadBook1_PageFlipEnded(object sender, Telerik.Windows.Controls.PageFlipEventArgs e)
        {
            RadBookItem flippedPage = e.Page;
        }
        private void RadBook1_PageFlipStarted(object sender, Telerik.Windows.Controls.PageFlipEventArgs e)
        {
            RadBookItem flippedPage = e.Page;
        }
        private void RadBook1_PreviewPageFlipStarted(object sender, Telerik.Windows.Controls.PageFlipEventArgs e)
        {
            RadBookItem flippedPage = e.Page;
            e.Handled = true;//if the page flip should stop
        }
    }
    // << radbook-features-events-block_2-cs
}
