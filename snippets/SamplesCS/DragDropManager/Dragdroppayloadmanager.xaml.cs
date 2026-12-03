using Telerik.Windows.Controls;
using System.Windows;
using System.Collections;
using System.Collections.ObjectModel;
using System.Linq;
using Telerik.Windows.DragDrop;
using Telerik.Windows.DragDrop.Behaviors;

namespace WpfApplication.SamplesCS.DragDropManagerCode
{
    public partial class Dragdroppayloadmanager : Window
    {
        public Dragdroppayloadmanager()
        {
            this.InitializeComponent();
        }

        public class Customer
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public int Age { get; set; }
        }



        private void WireDragInitializeHandler()
        {
            // >> dragdropmanager-dragdroppayloadmanager-block_3-cs
            DragDropManager.AddDragInitializeHandler(this.ListBox1, OnDragInitialize);
            // << dragdropmanager-dragdroppayloadmanager-block_3-cs
        }

        // >> dragdropmanager-dragdroppayloadmanager-block_4-cs
        public class CustomerToStringConverter : DataConverter
        {
            public override object ConvertTo(object data, string format)
            {
                if (format == typeof(string).FullName && DataObjectHelper.GetDataPresent(data, "DragData", false))
                {
                    var customer = DataObjectHelper.GetData(data, "DragData", false) as Customer;
                    var fullInfoString = "Name: " + customer.FirstName + " " + customer.LastName + ", Age: " + customer.Age;
                    return fullInfoString;
                }

                return null;
            }

            public override string[] GetConvertToFormats()
            {
                return new string[] { typeof(string).FullName };
            }
        }
        // << dragdropmanager-dragdroppayloadmanager-block_4-cs

        // >> dragdropmanager-dragdroppayloadmanager-block_5-cs
        private void OnDragInitialize(object sender, DragInitializeEventArgs e)
        {
            e.AllowedEffects = DragDropEffects.All;
            var payload = DragDropPayloadManager.GeneratePayload(new CustomerToStringConverter());
            var data = ((FrameworkElement)e.OriginalSource).DataContext;
            payload.SetData("DragData", data);
            e.Data = payload;
            e.Handled = true;
        }
        // << dragdropmanager-dragdroppayloadmanager-block_5-cs

        private void WireDropHandler()
        {
            // >> dragdropmanager-dragdroppayloadmanager-block_6-cs
            DragDropManager.AddDropHandler(this.ListBox2, OnDrop);
            // << dragdropmanager-dragdroppayloadmanager-block_6-cs
        }

        // >> dragdropmanager-dragdroppayloadmanager-block_7-cs
        private void OnDrop(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            var data = DragDropPayloadManager.GetDataFromObject(e.Data, typeof(string).FullName);
            ((IList)(sender as RadListBox).ItemsSource).Add(data);
            DragDropPayloadManager.SetData(e.Data, "IsDropSuccessful", true);
            e.Handled = true;
        }
        // << dragdropmanager-dragdroppayloadmanager-block_7-cs

        private void WireDragDropCompletedHandler()
        {
            // >> dragdropmanager-dragdroppayloadmanager-block_8-cs
            DragDropManager.AddDragDropCompletedHandler(this.ListBox2, OnDragDropCompleted);
            // << dragdropmanager-dragdroppayloadmanager-block_8-cs
        }

        // >> dragdropmanager-dragdroppayloadmanager-block_9-cs
        private void OnDragDropCompleted(object sender, DragDropCompletedEventArgs e)
        {
            var isDropSuccessful = DragDropPayloadManager.GetDataFromObject(e.Data, "IsDropSuccessful");

            if (isDropSuccessful != null && (bool)isDropSuccessful)
            {
                var data = DragDropPayloadManager.GetDataFromObject(e.Data, "DragData");
                ((IList)(sender as RadListBox).ItemsSource).Remove(data);
            }

            e.Handled = true;
        }
        // << dragdropmanager-dragdroppayloadmanager-block_9-cs

        private void WireDragOverHandler()
        {
            // >> dragdropmanager-dragdroppayloadmanager-block_10-cs
            DragDropManager.AddDragOverHandler(this.ListBox2, OnDragOver);
            // << dragdropmanager-dragdroppayloadmanager-block_10-cs
        }

        // >> dragdropmanager-dragdroppayloadmanager-block_11-cs
        private void OnDragOver(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            var formats = DragDropPayloadManager.GetFormats(e.Data, true);

            if (formats.Contains(typeof(string).FullName))
            {
                e.Effects = DragDropEffects.Move;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }

            e.Handled = true;
        }
        // << dragdropmanager-dragdroppayloadmanager-block_11-cs

    }
    class ViewModel
    {

    }
    class WrapperClass
    {
        public class Customer
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public int Age { get; set; }
        }
        // >> dragdropmanager-dragdroppayloadmanager-block_1-cs
        public class ViewModel : ViewModelBase
        {
            public ObservableCollection<Customer> ItemsSource1 { get; set; }
            public ObservableCollection<string> ItemsSource2 { get; set; }

            public ViewModel()
            {
                this.ItemsSource1 = new ObservableCollection<Customer>
                    {
                        new Customer { FirstName= "John", LastName = "Smith", Age = 24},
                        new Customer { FirstName= "George", LastName = "Lucas", Age = 35},
                        new Customer { FirstName= "Justin", LastName = "Marks", Age = 16},
                        new Customer { FirstName= "Emily", LastName = "Rose", Age = 40},
                        new Customer { FirstName= "Mike", LastName = "Jones", Age = 20},
                    };

                this.ItemsSource2 = new ObservableCollection<string>();
            }
        }
        // << dragdropmanager-dragdroppayloadmanager-block_1-cs
    }


}