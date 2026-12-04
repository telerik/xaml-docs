using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class HierarchicalGridviewBasicHierarchies : Window
    {
        private RadGridView clubsGrid;

        public HierarchicalGridviewBasicHierarchies()
        {
            this.InitializeComponent();

            // >> radgridview-hierarchical-gridview-basic-hierarchies-example_2_defining_the_gridviewtabledefinition_programmatically-cs
            GridViewTableDefinition td = new GridViewTableDefinition();
            td.Relation = new PropertyRelation("Orders");
            // << radgridview-hierarchical-gridview-basic-hierarchies-example_2_defining_the_gridviewtabledefinition_programmatically-cs

            // >> radgridview-hierarchical-gridview-basic-hierarchies-example_4_adding_the_gridviewtabledefinition_to_the_childtabledefinitions_programmatically-cs
            this.radGridView.ChildTableDefinitions.Add(td);
            // << radgridview-hierarchical-gridview-basic-hierarchies-example_4_adding_the_gridviewtabledefinition_to_the_childtabledefinitions_programmatically-cs

            // >> radgridview-hierarchical-gridview-basic-hierarchies-example_5_call_the_isexpanded_method_of_radgridview-cs
            bool isExpanded = this.clubsGrid.IsExpanded(this.clubsGrid.Items[0]);
            // << radgridview-hierarchical-gridview-basic-hierarchies-example_5_call_the_isexpanded_method_of_radgridview-cs
        }        
    }

    // >> radgridview-hierarchical-gridview-basic-hierarchies-example_6_defining_the_styleselector_for_the_expand_button-cs
    public class MyHierarchyExpandButtonStyleSelector : System.Windows.Controls.StyleSelector
    {
        public Style BigStadiumStyle { get; set; }
        public Style SmallStadiumStyle { get; set; }

        public override Style SelectStyle(object item, DependencyObject container)
        {
            if (item is Club)
            {
                Club club = item as Club;
                if (club.StadiumCapacity > 50000)
                {
                    return BigStadiumStyle;
                }
                else
                {
                    return SmallStadiumStyle;
                }
            }
            return null;
        }
    }
    // << radgridview-hierarchical-gridview-basic-hierarchies-example_6_defining_the_styleselector_for_the_expand_button-cs
}