using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class HowToHowtoUseCommandsWithRadribbonviewButtons : Window
    {
        public HowToHowtoUseCommandsWithRadribbonviewButtons()
        {
            this.InitializeComponent();
        }

        // >> radribbonview-how-to-howto-use-commands-with-radribbonview-buttons-block_1-cs
        public class ButtonViewModel
        {
            public ButtonViewModel()
            {
                this.MyCommand = new DelegateCommand(p => Execute(p), p => CanExecute(p));
            }

            public DelegateCommand MyCommand { get; set; }

            private bool CanExecute(object p)
            {
                if (p != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

            private void Execute(object p)
            {
                MessageBox.Show("Executed: \n" + p.ToString());
            }
        }
        // << radribbonview-how-to-howto-use-commands-with-radribbonview-buttons-block_1-cs

        // >> radribbonview-how-to-howto-use-commands-with-radribbonview-buttons-block_3-cs
        public void SetDataContext()
        {
            this.DataContext = new ButtonViewModel();
        }
        // << radribbonview-how-to-howto-use-commands-with-radribbonview-buttons-block_3-cs

    }
}