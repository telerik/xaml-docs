using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class ItemsManipulationRaddiagramsFeaturesDelete : Window
    {
        RadDiagram diagram;
        public ItemsManipulationRaddiagramsFeaturesDelete()
        {
            this.InitializeComponent();
            // >> raddiagram-items-manipulation-raddiagrams-features-delete-block_1-cs
            this.diagram.Items.RemoveAt(3);
            this.diagram.Items.Remove(this.diagram.SelectedItems);
            // << raddiagram-items-manipulation-raddiagrams-features-delete-block_1-cs
        }


    }
}