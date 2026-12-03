using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class PopulatingWithDataItemEditTemplateSelector : Window
    {
        public PopulatingWithDataItemEditTemplateSelector()
        {
            this.InitializeComponent();
        }

    }
    // >> radtreeview-populating-with-data-item-edit-template-selector-block_5-cs
    public class LeagueDataTemplateSelector : DataTemplateSelector
    {
        public DataTemplate LeagueTemplate { get; set; }
        public DataTemplate DivisionTemplate { get; set; }
        public DataTemplate TeamTemplate { get; set; }
        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is League)
                return this.LeagueTemplate;
            else if (item is Division)
                return this.DivisionTemplate;
            else
            {
                return this.TeamTemplate;
            }

        }
    }
    // << radtreeview-populating-with-data-item-edit-template-selector-block_5-cs
    // >> radtreeview-populating-with-data-item-edit-template-selector-block_8-cs
    public class LeagueItemEditTemplateSelector : DataTemplateSelector
    {
        private DataTemplate leagueTemplate;
        private DataTemplate divisionTemplate;
        private DataTemplate teamTemplate;
        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is League)
                return this.leagueTemplate;
            else if (item is Division)
                return this.divisionTemplate;
            else if (item is Team)
                return this.teamTemplate;
            return null;
        }
        public DataTemplate LeagueTemplate
        {
            get
            {
                return leagueTemplate;
            }
            set
            {
                leagueTemplate = value;
            }
        }
        public DataTemplate DivisionTemplate
        {
            get
            {
                return divisionTemplate;
            }
            set
            {
                divisionTemplate = value;
            }
        }
        public DataTemplate TeamTemplate
        {
            get
            {
                return teamTemplate;
            }
            set
            {
                teamTemplate = value;
            }
        }
    }
    // << radtreeview-populating-with-data-item-edit-template-selector-block_8-cs
}