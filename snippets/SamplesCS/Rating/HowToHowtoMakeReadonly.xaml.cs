using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Rating
{
    public partial class HowToHowtoMakeReadonly : Window
    {
        public HowToHowtoMakeReadonly()
        {
            this.InitializeComponent();
        }

        private void Block3Method()
        {
            // >> radrating-how-to-howto-make-readonly-block_3-cs
            this.radRating.IsReadOnly = true;
            // << radrating-how-to-howto-make-readonly-block_3-cs
        }
    }
}