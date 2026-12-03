using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class HowtoDisplayScroll : Window
    {
        public HowtoDisplayScroll()
        {
            this.InitializeComponent();
        }

        // >> raddiagram-howto-display-scroll-block_3-cs
        private void EnableScrollBars()
        {
            ScrollViewer.SetHorizontalScrollBarVisibility(xDiagram, ScrollBarVisibility.Visible);
            ScrollViewer.SetVerticalScrollBarVisibility(xDiagram, ScrollBarVisibility.Visible);
        }
        // << raddiagram-howto-display-scroll-block_3-cs
    }
}