using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
using Telerik.Windows.Controls.Data.DataFilter;

namespace WpfApplication.SamplesCS.DataFilter
{
    // >> raddatafilter-how-to-create-custom-filter-editors-block_4-cs
    public partial class CustomFilterEditorsSample : UserControl
    {
        public CustomFilterEditorsSample()
        {
            InitializeComponent();
            this.radDataFilter.Source = SampleData.GetEmployees();
        }
        private void radDataFilter_EditorCreated(object sender, EditorCreatedEventArgs e)
        {
            switch (e.ItemPropertyDefinition.PropertyName)
            {
                case "Title":
                    ((RadComboBox)e.Editor).ItemsSource = this.GetTitles();
                    break;
            }
        }
        public List<string> GetTitles()
        {
            return new List<string>() { "Owner", "Sales Representative", "Sales Associate", "Sales Agent", "Marketing Assistent" };
        }
    }
    // << raddatafilter-how-to-create-custom-filter-editors-block_4-cs
}
