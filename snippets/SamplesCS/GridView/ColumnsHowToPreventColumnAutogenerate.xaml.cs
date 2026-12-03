using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsHowToPreventColumnAutogenerate : Window
    {
        public class Player
        {
        }

        public ColumnsHowToPreventColumnAutogenerate()
        {
            this.InitializeComponent();
        }

        // >> radgridview-columns-how-to-prevent-column-autogenerate-example_1_using_dataannotations-cs
        private ObservableCollection<Player> players;

        [Display(AutoGenerateField = false)]
        public ObservableCollection<Player> Players
        {
            get
            {
                if (null == this.players)
                {
                    this.players = new ObservableCollection<Player>();
                }
                return this.players;
            }
        }
        // << radgridview-columns-how-to-prevent-column-autogenerate-example_1_using_dataannotations-cs

        // >> radgridview-columns-how-to-prevent-column-autogenerate-example_2_canceling_adding_a_column_in_autogeneratingcolumn_event-cs
        private void clubsGrid_AutoGeneratingColumn(object sender, GridViewAutoGeneratingColumnEventArgs e)
        {
            if (e.Column.UniqueName == "Players")
            {
                e.Cancel = true;
            }
        }
        // << radgridview-columns-how-to-prevent-column-autogenerate-example_2_canceling_adding_a_column_in_autogeneratingcolumn_event-cs
    }
}