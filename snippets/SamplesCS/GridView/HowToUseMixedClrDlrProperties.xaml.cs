using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Dynamic;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class HowToUseMixedClrDlrProperties : Window
    {
        public HowToUseMixedClrDlrProperties()
        {
            this.InitializeComponent();
        }

        // >> radgridview-how-to-use-mixed-clr-dlr-properties-example_1_dynamicobject_implementation-cs
        public class RowInfo : DynamicObject, INotifyPropertyChanged
        {
            private int id;
            private readonly IDictionary<string, object> data = new Dictionary<string, object>();

            public event PropertyChangedEventHandler PropertyChanged;

            // CLR property
            public int Id
            {
                get { return id; }
                set { id = value; OnPropertyChanged("Id"); }
            }

            public override IEnumerable<string> GetDynamicMemberNames()
            {
                return data.Keys;
            }

            public override bool TryGetMember(GetMemberBinder binder, out object result)
            {
                if (binder.Name == nameof(this.Id))
                {
                    result = this.Id;
                }
                else
                {
                    result = this[binder.Name];
                }

                return true;
            }

            public override bool TrySetMember(SetMemberBinder binder, object value)
            {
                this[binder.Name] = value;
                return true;
            }

            public object this[string columnName]
            {
                get
                {
                    if (data.ContainsKey(columnName))
                    {
                        return data[columnName];
                    }
                    return null;
                }
                set
                {
                    if (!data.ContainsKey(columnName))
                    {
                        data.Add(columnName, value);
                        OnPropertyChanged(columnName);
                    }
                    else
                    {
                        if (data[columnName] != value)
                        {
                            data[columnName] = value;
                            OnPropertyChanged(columnName);
                        }
                    }
                }
            }

            private void OnPropertyChanged(string propertyName)
            {
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
                }
            }
        }
        // << radgridview-how-to-use-mixed-clr-dlr-properties-example_1_dynamicobject_implementation-cs

        public class MyUserControl : UserControl
        {
            public void InitializeComponent()
            {
            }

            // >> radgridview-how-to-use-mixed-clr-dlr-properties-example_2_populating_with_data-cs
            public MyUserControl()
            {
                InitializeComponent();

                var data = new ObservableCollection<RowInfo>();
                for (int i = 0; i < 100; i++)
                {
                    var row = new RowInfo() { Id = i };
                    for (int j = 0; j < 5; j++)
                    {
                        row[string.Format("Column{0}", j)] = string.Format("Cell {0} {1}", i, j);
                    }

                    data.Add(row);
                }

                this.DataContext = data;
            }
            // << radgridview-how-to-use-mixed-clr-dlr-properties-example_2_populating_with_data-cs
        }
    }
}