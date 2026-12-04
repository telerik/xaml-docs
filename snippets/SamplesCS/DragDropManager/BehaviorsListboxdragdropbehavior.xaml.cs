using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ScheduleView;
using Telerik.Windows.DragDrop.Behaviors;

namespace WpfApplication.SamplesCS.DragDropManagerCode
{
    public partial class BehaviorsListboxdragdropbehavior : Window
    {
        public BehaviorsListboxdragdropbehavior()
        {
            this.InitializeComponent();
        }



    }
    public class MyItemClass
    {
    }
    // >> dragdropmanager-behaviors-listboxdragdropbehavior-creating_custom_drag_drop_behavior_that_allows_copy_items_in_the_same_listbox_instance-cs
    public class CustomListBoxDragDropBehavior : ListBoxDragDropBehavior
    {
        protected override IEnumerable<object> CopyDraggedItems(Telerik.Windows.DragDrop.Behaviors.DragDropState state)
        {
            var copiedItems = new List<object>();
            foreach (object item in state.DraggedItems)
            {
                object copy = CreateItemCopy(item);
                copiedItems.Add(copy);
            }
            return copiedItems;
        }

        private object CreateItemCopy(object originaItem)
        {
            return originaItem; // create and return a copy of the item

        }
    }
    // << dragdropmanager-behaviors-listboxdragdropbehavior-creating_custom_drag_drop_behavior_that_allows_copy_items_in_the_same_listbox_instance-cs
    // >> dragdropmanager-behaviors-listboxdragdropbehavior-creating_the_dataconverter_class-cs
    public class CustomerToAppointmentConverter : DataConverter
    {
        public override string[] GetConvertToFormats()
        {
            return new string[] { typeof(Appointment).FullName, typeof(Customer).FullName };
        }

        public override object ConvertTo(object data, string format)
        {
            var customers = (IEnumerable)DataObjectHelper.GetData(data, typeof(Customer), false);
            if (customers != null && format == typeof(Appointment).FullName)
            {
                return customers.OfType<Customer>().Select(c => new Appointment { Subject = c.Name });
            }
            var appointments = (IEnumerable)DataObjectHelper.GetData(data, typeof(Appointment), false);
            if (appointments != null && format == typeof(Customer).FullName)
            {
                return appointments.OfType<Appointment>().Select(a => new Customer { Name = a.Subject });
            }
            return null;
        }
    }
    // << dragdropmanager-behaviors-listboxdragdropbehavior-creating_the_dataconverter_class-cs
    public class Customer
    {
        public string Name { get; set; }
    }
}