using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DateTimePicker
{
    public partial class HowToHideShowPopUpInCode : Window
    {
        private RadDateTimePicker radDateTimePicker;

        public HowToHideShowPopUpInCode()
        {
            this.InitializeComponent();
        }

        private void Block1Method()
        {
            // >> raddatetimepicker-how-to-hide-show-pop-up-in-code-block_1-cs
            this.radDateTimePicker.IsDropDownOpen = true;
            // << raddatetimepicker-how-to-hide-show-pop-up-in-code-block_1-cs
        }
    }
}