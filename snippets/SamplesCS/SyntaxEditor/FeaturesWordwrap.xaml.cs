using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.SyntaxEditor
{
    public partial class FeaturesWordwrap : Window
    {
        public FeaturesWordwrap()
        {
            this.InitializeComponent();
            // >> radsyntaxeditor-features-wordwrap-block_2-cs
            this.syntaxEditor.IsWordWrapEnabled = true;
            // << radsyntaxeditor-features-wordwrap-block_2-cs
        }



    }
}