using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.CardView
{
    public partial class AppearanceCustomizingCards : Window
    {
        public AppearanceCustomizingCards()
        {
            this.InitializeComponent();
        }
        // >> radcardview-appearance-customizing-cards-example_6_execute_radcardview_commands-xaml
        private void OnCardBeginEdit(object sender, MouseButtonEventArgs e)
        {
            // start editing
            this.cardView.PendingCommands.Add(Telerik.Windows.Controls.RadCardViewCommands.BeginEdit);
            this.cardView.ExecutePendingCommand();
        }

        private void OnCardCommitEdit(object sender, MouseButtonEventArgs e)
        {
            // commit edit
            this.cardView.PendingCommands.Add(Telerik.Windows.Controls.RadCardViewCommands.CommitEdit);
            this.cardView.ExecutePendingCommand();
        }
        // << radcardview-appearance-customizing-cards-example_6_execute_radcardview_commands-xaml
    }
}