using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.MultiColumnComboBox
{
    public partial class FeaturesSearchAsYouType : Window
    {
        RadMultiColumnComboBox radMultiColumnComboBox;
        public FeaturesSearchAsYouType()
        {
            this.InitializeComponent();
            // >> radmulticolumncombobox-features-search-as-you-type-block_2-cs
            this.radMultiColumnComboBox.SearchStateManager.HighlightMatches = false;
            // << radmulticolumncombobox-features-search-as-you-type-block_2-cs
        }



    }
}