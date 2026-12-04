using Telerik.Windows.Controls;
using System.Windows;
using System.Collections;
using System.Linq;
using Telerik.Windows.DragDrop.Behaviors;

namespace WpfApplication.SamplesCS.ListBox
{
    public partial class DragAndDropFeaturesDragdrop : Window
    {
        public DragAndDropFeaturesDragdrop()
        {
            this.InitializeComponent();
        }
    }

    public class Product
    {
        public string Name { get; set; }
    }

    public class Order
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
    }

    // >> radlistbox-drag-and-drop-features-dragdrop-block_6-cs
    public class ProductToOrderConverter : DataConverter
    {
        public override string[] GetConvertToFormats()
        {
            return new string[] { typeof(Product).FullName, typeof(Order).FullName };
        }
        public override object ConvertTo(object data, string format)
        {
            var payload = (IEnumerable)DataObjectHelper.GetData(data, typeof(Product), false);
            if (payload != null)
            {
                return payload.OfType<Product>().Select(a => new Order
                {
                    Name = a.Name,
                    Quantity = 1
                });
            }
            return null;
        }
    }
    // << radlistbox-drag-and-drop-features-dragdrop-block_6-cs
}