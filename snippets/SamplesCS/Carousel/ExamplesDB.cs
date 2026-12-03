using Telerik.Windows.Controls;
using System.Data;

namespace WpfApplication.SamplesCS.Carousel
{
    public class ExamplesDB
    {
        public DataView GetCustomersView()
        {
            DataTable table = new DataTable();
            return table.DefaultView;
        }
    }
}
