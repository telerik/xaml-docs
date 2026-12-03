using Telerik.Windows.Controls;
using System.Windows;
using System;

namespace WpfApplication.SamplesCS.ListBox
{
    public partial class FeaturesAutocomplete : Window
    {
        public FeaturesAutocomplete()
        {
            this.InitializeComponent();
        }

        private void Block3()
        {
            // >> radlistbox-features-autocomplete-block_3-cs
            radListBox.IsTextSearchEnabled = false;
            // << radlistbox-features-autocomplete-block_3-cs
        }

        private void Block4()
        {
            // >> radlistbox-features-autocomplete-block_4-cs
            Telerik.Windows.Controls.Primitives.AutocompleteBehavior.AutoCompleteTimeout = TimeSpan.FromSeconds(2);
            // << radlistbox-features-autocomplete-block_4-cs
        }

    }
}