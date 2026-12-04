using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System;
using System.Windows.Automation;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class EventsWorkingWithItemPreparedEvent : Window
    {
        public EventsWorkingWithItemPreparedEvent()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-events-working-with-item-prepared-event-block_1-cs
        public class DataItem
        {
            public DataItem()
            {
                this.Items = new List<DataItem>();
            }

            public string Name
            {
                get;
                set;
            }

            public System.Windows.Automation.ToggleState CheckState
            {
                get;
                set;
            }

            public List<DataItem> Items
            {
                get;
                set;
            }
        }
        // << radtreeview-events-working-with-item-prepared-event-block_1-cs

        // >> radtreeview-events-working-with-item-prepared-event-block_3-cs
        public class RawDataSource : List<DataItem>
        {
            public RawDataSource()
            {
                Random rand = new Random((int)DateTime.Now.Ticks);
                for (int i = 1; i < 11; i++)
                {
                    DataItem item = new DataItem()
                    {
                        Name = String.Format("Item {0}", i.ToString()),
                        CheckState = GetToggleState(rand.Next(0, 3))
                    };
                    for (int j = 1; j < 11; j++)
                    {
                        DataItem subItem = new DataItem()
                        {
                            Name = String.Format("Item {0}.{1}", i.ToString(), j.ToString()),
                            CheckState = GetToggleState(rand.Next(0, 3))
                        };
                        item.Items.Add(subItem);
                    }
                    this.Add(item);
                }
            }

            private ToggleState GetToggleState(int code)
            {
                switch (code)
                {
                    case 0:
                        return System.Windows.Automation.ToggleState.Off;
                    case 1:
                        return System.Windows.Automation.ToggleState.On;
                    case 2:
                        return System.Windows.Automation.ToggleState.Indeterminate;
                    default:
                        return System.Windows.Automation.ToggleState.Off;
                }
            }
        }
        // << radtreeview-events-working-with-item-prepared-event-block_3-cs

        // >> radtreeview-events-working-with-item-prepared-event-block_9-cs
        private void radTreeView_ItemPrepared(object sender, Telerik.Windows.Controls.RadTreeViewItemPreparedEventArgs e)
        {
            e.PreparedItem.CheckState = (e.PreparedItem.Item as DataItem).CheckState;
        }
        // << radtreeview-events-working-with-item-prepared-event-block_9-cs

        // >> radtreeview-events-working-with-item-prepared-event-block_11-cs
        private void radTreeView_ItemPrepared2(object sender, Telerik.Windows.Controls.RadTreeViewItemPreparedEventArgs e)
        {
            e.PreparedItem.CheckState = (e.PreparedItem.Item as DataItem).CheckState;
            e.PreparedItem.Checked += new EventHandler<Telerik.Windows.RadRoutedEventArgs>(PreparedItem_Checked);
            e.PreparedItem.Unchecked += new EventHandler<Telerik.Windows.RadRoutedEventArgs>(PreparedItem_Unchecked);
        }

        void PreparedItem_Unchecked(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {
            RadTreeViewItem item = sender as RadTreeViewItem;
            if (item != null)
            {
                (item.Item as DataItem).CheckState = System.Windows.Automation.ToggleState.Off;
            }
        }

        void PreparedItem_Checked(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {
            RadTreeViewItem item = sender as RadTreeViewItem;
            if (item != null)
            {
                (item.Item as DataItem).CheckState = System.Windows.Automation.ToggleState.On;
            }
        }
        // << radtreeview-events-working-with-item-prepared-event-block_11-cs

    }
    class RawDataSource
    {


    }
}