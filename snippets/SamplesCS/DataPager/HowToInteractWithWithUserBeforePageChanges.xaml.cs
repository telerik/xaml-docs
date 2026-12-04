using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DataPager
{
    public partial class HowToInteractWithWithUserBeforePageChanges : Window
    {
        public HowToInteractWithWithUserBeforePageChanges()
        {
            this.InitializeComponent();
        }

        // >> raddatapager-how-to-interact-with-with-user-before-page-changes-block_2-cs

        private bool myCondition;
        private void radDataPager_PageIndexChanging(object sender, PageIndexChangingEventArgs e)
        {
            if (myCondition)
            {
                MessageBoxResult result = MessageBox.Show("There is unsaved data! Are you sure you want to continue?", "Confirm", MessageBoxButton.OKCancel);
                if (result == MessageBoxResult.Cancel)
                {
                    e.Cancel = true;
                }
            }
        }
        // << raddatapager-how-to-interact-with-with-user-before-page-changes-block_2-cs
    }
}