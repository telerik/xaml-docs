using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TreeMap
{
    public partial class Selection : Window
    {
        private RadTreeMap treeMap;

        public Selection()
        {
            this.InitializeComponent();
            // >> radtreemap-selection-block_2-cs
            treeMap.IsSelectionEnabled = true;
            // << radtreemap-selection-block_2-cs

            // >> radtreemap-selection-block_5-cs
            treeMap.SelectionMode = System.Windows.Controls.SelectionMode.Extended;
            // << radtreemap-selection-block_5-cs
        }



    }
}