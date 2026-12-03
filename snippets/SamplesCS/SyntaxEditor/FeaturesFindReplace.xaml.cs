using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.SyntaxEditor
{
    public partial class FeaturesFindReplace : Window
    {
        public FeaturesFindReplace()
        {
            this.InitializeComponent();

            // >> radsyntaxeditor-features-find-replace-block_2-cs

            this.SyntaxEditor.SearchPanelWidth = 600;
            // << radsyntaxeditor-features-find-replace-block_2-cs
        }


    }
}