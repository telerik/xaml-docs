using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class PopulatingWithDataItemContainerStyleSelector : Window
    {
        public PopulatingWithDataItemContainerStyleSelector()
        {
            this.InitializeComponent();
        }



    }
    // >> radtreeview-populating-with-data-item-container-style-selector-block_7-cs
    public class LeagueItemContainerStyleSelector : StyleSelector
    {
        private Style leagueStyle;
        private Style divisionStyle;
        private Style teamStyle;
        public override Style SelectStyle(object item, DependencyObject container)
        {
            if (item is League)
                return this.leagueStyle;
            else if (item is Division)
                return this.divisionStyle;
            else if (item is Team)
                return this.teamStyle;
            return null;
        }
        public Style LeagueStyle
        {
            get
            {
                return this.leagueStyle;
            }
            set
            {
                this.leagueStyle = value;
            }
        }
        public Style DivisionStyle
        {
            get
            {
                return this.divisionStyle;
            }
            set
            {
                this.divisionStyle = value;
            }
        }
        public Style TeamStyle
        {
            get
            {
                return this.teamStyle;
            }
            set
            {
                this.teamStyle = value;
            }
        }
    }
    // << radtreeview-populating-with-data-item-container-style-selector-block_7-cs
}

namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataItemContainerStyleSelectorBlock5
{
    using System.Windows.Controls;

    // >> radtreeview-populating-with-data-item-container-style-selector-block_5-cs
    public class LeagueItemContainerStyleSelector : StyleSelector
    {
    }
    // << radtreeview-populating-with-data-item-container-style-selector-block_5-cs
}