using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.SyntaxEditor
{
    public partial class FeaturesSelection : Window
    {
        public FeaturesSelection()
        {
            this.InitializeComponent();
            // >> radsyntaxeditor-features-selection-block_2-cs

            this.syntaxEditor.SelectionFill = new System.Windows.Media.SolidColorBrush(Colors.Red);
            this.syntaxEditor.SelectionFill.Opacity = 0.2;
            this.syntaxEditor.SelectionStroke = System.Windows.Media.Brushes.DarkRed;
            // << radsyntaxeditor-features-selection-block_2-cs

            // >> radsyntaxeditor-features-selection-block_4-cs

            var selectedText = this.syntaxEditor.Selection.GetSelectedText();
            // << radsyntaxeditor-features-selection-block_4-cs

            // >> radsyntaxeditor-features-selection-block_6-cs

            this.syntaxEditor.IsSelectionEnabled = false;
            // << radsyntaxeditor-features-selection-block_6-cs
        }



    }
}