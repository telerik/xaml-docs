using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.MaskedInput
{
    public partial class FeaturesMaskedinputControlsCurrency : Window
    {
        public FeaturesMaskedinputControlsCurrency()
        {
            this.InitializeComponent();
        }
        // >> radmaskedinput-features-maskedinput-controls-currency-block_2-xaml
        public class ViewModel : ViewModelBase
        {
            private decimal? amount;

            public ViewModel()
            {
                this.Amount = 12345.67m;
            }

            public decimal? Amount
            {
                get { return this.amount; }
                set
                {
                    if (this.amount != value)
                    {
                        this.amount = value;
                        this.OnPropertyChanged("Amount");
                    }
                }
            }
        }
        // << radmaskedinput-features-maskedinput-controls-currency-block_2-xaml
    }
}