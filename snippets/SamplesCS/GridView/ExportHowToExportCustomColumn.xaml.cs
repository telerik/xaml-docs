using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportHowToExportCustomColumn : Window
    {
        public ExportHowToExportCustomColumn()
        {
            this.InitializeComponent();
        }

        public class CustomGridViewDataColumn : GridViewDataColumn
        {
            // >> radgridview-export-how-to-export-custom-column-block_1-cs
            protected override object GetCellContent(object item)
            {
                var columnProperty = item.GetType().GetProperty(this.DataMemberBinding.Path.Path);
                return string.Format("@ {0} @", columnProperty.GetValue(item, null) as string);
            }
            // << radgridview-export-how-to-export-custom-column-block_1-cs

            // >> radgridview-export-how-to-export-custom-column-block_2-cs
            protected override object GetExportCellContent(object item)
            {
                var columnProperty = item.GetType().GetProperty(this.DataMemberBinding.Path.Path);
                return string.Format("@ {0} @", columnProperty.GetValue(item, null) as string);
            }
            // << radgridview-export-how-to-export-custom-column-block_2-cs
        }
    }
}