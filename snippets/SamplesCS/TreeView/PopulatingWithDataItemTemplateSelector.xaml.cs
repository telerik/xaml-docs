using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class PopulatingWithDataItemTemplateSelector : Window
    {
        public PopulatingWithDataItemTemplateSelector()
        {
            this.InitializeComponent();
        }

    }
    class WrapperClass6
    {
        public class LeagueDataTemplateSelector : DataTemplateSelector
        {
            // >> radtreeview-populating-with-data-item-template-selector-block_3-cs
            private HierarchicalDataTemplate leagueTemplate;
            private HierarchicalDataTemplate divisionTemplate;
            private DataTemplate teamTemplate;
            public LeagueDataTemplateSelector()
            {
            }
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
            public HierarchicalDataTemplate LeagueTemplate
            {
                get
                {
                    return this.leagueTemplate;
                }
                set
                {
                    this.leagueTemplate = value;
                }
            }
            public HierarchicalDataTemplate DivisionTemplate
            {
                get
                {
                    return this.divisionTemplate;
                }
                set
                {
                    this.divisionTemplate = value;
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
                    this.teamTemplate = value;
                }
            }
            // << radtreeview-populating-with-data-item-template-selector-block_3-cs
        }
    }
}

namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataItemTemplateSelectorBlock1
{
    using System.Windows.Controls;

    // >> radtreeview-populating-with-data-item-template-selector-block_1-cs
    public class LeagueDataTemplateSelector : DataTemplateSelector
    {
    }
    // << radtreeview-populating-with-data-item-template-selector-block_1-cs
}