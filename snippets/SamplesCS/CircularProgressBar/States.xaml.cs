using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.CircularProgressBar
{
    public partial class States : Window
    {
        public States()
        {
            this.InitializeComponent();
            void FirstMethod()
            {
                // >> radcircularprogressbar-states-setting_the_determinate_state_in_code-cs
                RadCircularProgressBar radCircularProgressBar = new RadCircularProgressBar();
                radCircularProgressBar.Value = 0.75;
                radCircularProgressBar.IsIndeterminate = false;
                // << radcircularprogressbar-states-setting_the_determinate_state_in_code-cs
            }

            void SecondMethod()
            {
                // >> radcircularprogressbar-states-setting_the_indeterminate_state_in_code-cs
                RadCircularProgressBar radCircularProgressBar = new RadCircularProgressBar();
                radCircularProgressBar.IsIndeterminate = true;
                // << radcircularprogressbar-states-setting_the_indeterminate_state_in_code-cs
            }

            void ThirdMethod()
            {
                // >> radcircularprogressbar-states-setting_the_indeterminateindicatorratio_in_code-cs
                RadCircularProgressBar radCircularProgressBar = new RadCircularProgressBar();
                radCircularProgressBar.IsIndeterminate = true;
                radCircularProgressBar.IndeterminateIndicatorRatio = 0.75;
                // << radcircularprogressbar-states-setting_the_indeterminateindicatorratio_in_code-cs
            }
        }


    }
}