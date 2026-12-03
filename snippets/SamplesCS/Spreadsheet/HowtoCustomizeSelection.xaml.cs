using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class HowtoCustomizeSelection : Window
    {
        public HowtoCustomizeSelection()
        {
            this.InitializeComponent();
            // >> radspreadsheet-howto-customize-selection-block_2-cs
            Brush strokeBrush = new SolidColorBrush(Colors.Green);
            Brush fillBrush = new SolidColorBrush(Colors.GreenYellow);
            fillBrush.Opacity = 0.5;

            this.radSpreadsheet.SelectionFill = fillBrush;
            this.radSpreadsheet.SelectionStroke = strokeBrush;
            this.radSpreadsheet.SelectionStrokeThickness = 2;
            // << radspreadsheet-howto-customize-selection-block_2-cs
        }



    }
}