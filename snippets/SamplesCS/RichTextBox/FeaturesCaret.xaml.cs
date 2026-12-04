using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.UI;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesCaret : Window
    {
        public FeaturesCaret()
        {
            this.InitializeComponent();
        }

        // >> radrichtextbox-features-caret-block_1-cs
        public class MyCaret : Caret
        {
            public MyCaret()
                : base()
            {
                this.EnableAsynchronousTextInsertion = false;
            }
        }
        // << radrichtextbox-features-caret-block_1-cs

        // >> radrichtextbox-features-caret-block_2-cs
        public class MyCaretFactory : ICaretFactory
        {
            public Caret CreateCaret()
            {
                return new MyCaret();
            }
        }
        // << radrichtextbox-features-caret-block_2-cs

    }
}