using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.GridView;
using Telerik.Windows.Data;
using WpfApplication.SamplesCS.PropertyGrid;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsHowToCreateCustomColumnEditor : Window
    {
        public ColumnsHowToCreateCustomColumnEditor()
        {
            this.InitializeComponent();

            // >> radgridview-columns-how-to-create-custom-column-editor-example_3_populating_radgridview-cs
            this.radGridView.ItemsSource = Club.GetClubs();
            // << radgridview-columns-how-to-create-custom-column-editor-example_3_populating_radgridview-cs
        }

        // >> radgridview-columns-how-to-create-custom-column-editor-example_1_business_object_definition-cs
        public class Club : INotifyPropertyChanged
        {
            private string name;
            private DateTime established;
            private int stadiumCapacity;
            private Captain captain;

            public Club(string name, DateTime established, int stadiumCapacity, Captain captain)
            {
                this.name = name;
                this.established = established;
                this.stadiumCapacity = stadiumCapacity;
                this.captain = captain;
            }

            public String Name
            {
                get { return this.name; }
                set
                {
                    if (this.name != value)
                    {
                        this.name = value;
                        this.OnPropertyChanged("Name");
                    }
                }
            }

            public DateTime Established
            {
                get
                {
                    return this.established;
                }
                set
                {
                    if (this.established != value)
                    {
                        this.established = value;
                        this.OnPropertyChanged("Established");
                    }
                }
            }

            public int StadiumCapacity
            {
                get { return this.stadiumCapacity; }
                set
                {
                    if (this.stadiumCapacity != value)
                    {
                        this.stadiumCapacity = value;
                        this.OnPropertyChanged("StadiumCapacity");
                    }
                }
            }

            public Captain Captain
            {
                get
                {
                    return this.captain;
                }
                set
                {
                    if (this.captain != value)
                    {
                        this.captain = value;
                        this.OnPropertyChanged("Captain");
                    }
                }
            }

            public static ObservableCollection<Club> GetClubs()
            {
                ObservableCollection<Club> clubs = new ObservableCollection<Club>();

                clubs.Add(new Club("Liverpool", new DateTime(1892, 1, 1, 13, 35, 15), 45362, new Captain("Steven Gerrard", Position.MF)));
                clubs.Add(new Club("Manchester Utd.", new DateTime(1878, 1, 1, 18, 45, 25), 76212, new Captain("Wayne Rooney", Position.FW)));
                clubs.Add(new Club("Chelsea", new DateTime(1905, 1, 1, 23, 45, 35), 42055, new Captain("John Terry", Position.DF)));
                clubs.Add(new Club("Arsenal", new DateTime(1886, 1, 1, 4, 55, 45), 60355, new Captain("Mikel Arteta", Position.MF)));

                return clubs;
            }

            public event PropertyChangedEventHandler PropertyChanged;

            protected virtual void OnPropertyChanged(PropertyChangedEventArgs args)
            {
                PropertyChangedEventHandler handler = this.PropertyChanged;
                if (handler != null)
                {
                    handler(this, args);
                }
            }

            private void OnPropertyChanged(string propertyName)
            {
                this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }
        // << radgridview-columns-how-to-create-custom-column-editor-example_1_business_object_definition-cs
    }

    public partial class CustomCaptainEditor
    {
        public void InitializeComponent()
        {
        }
    }

    // >> radgridview-columns-how-to-create-custom-column-editor-example_5_code_behind_definition_of_the_customcaptaineditor_usercontrol-cs
    public partial class CustomCaptainEditor : UserControl
    {
        public static readonly DependencyProperty CaptainNameProperty =
           DependencyProperty.Register("CaptainName", typeof(String), typeof(CustomCaptainEditor), new PropertyMetadata(null));

        public static readonly DependencyProperty CaptainPositionProperty =
            DependencyProperty.Register("CaptainPosition", typeof(Position), typeof(CustomCaptainEditor), new PropertyMetadata(null));

        public CustomCaptainEditor()
        {
            InitializeComponent();
        }

        public String CaptainName
        {
            get
            {
                return (String)this.GetValue(CaptainNameProperty);
            }
            set
            {
                this.SetValue(CaptainNameProperty, value);
            }
        }

        public Position CaptainPosition
        {
            get
            {
                return (Position)this.GetValue(CaptainPositionProperty);
            }
            set
            {
                this.SetValue(CaptainPositionProperty, value);
            }
        }

        private IEnumerable<EnumMemberViewModel> positions;

        public IEnumerable<EnumMemberViewModel> Positions
        {
            get
            {
                if (this.positions == null)
                {
                    this.positions = EnumDataSource.FromType(typeof(Position));
                }
                return this.positions;
            }
        }
    }
    // << radgridview-columns-how-to-create-custom-column-editor-example_5_code_behind_definition_of_the_customcaptaineditor_usercontrol-cs

    // >> radgridview-columns-how-to-create-custom-column-editor-example_6_definition_of_customcolumn_class-cs
    public class CustomColumn : GridViewBoundColumnBase
    {
        public override FrameworkElement CreateCellElement(GridViewCell cell, object dataItem)
        {
            TextBlock tb = cell.Content as TextBlock;
            if (tb == null)
            {
                tb = new TextBlock();
                tb.SetBinding(TextBlock.TextProperty, new Binding(this.DataMemberBinding.Path.Path) { Converter = new MyConverter() });
            }

            return tb;
        }

        public override FrameworkElement CreateCellEditElement(GridViewCell cell, object dataItem)
        {
            var editor = new CustomCaptainEditor();

            editor.SetBinding(CustomCaptainEditor.CaptainNameProperty,
                CreateBinding(string.Format("{0}.Name", this.DataMemberBinding.Path.Path)));
            editor.SetBinding(CustomCaptainEditor.CaptainPositionProperty,
                CreateBinding(string.Format("{0}.Position", this.DataMemberBinding.Path.Path)));

            return editor;
        }

        private Binding CreateBinding(string property)
        {
            Binding binding = new Binding(property);
            binding.Mode = BindingMode.TwoWay;
            binding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;

            return binding;
        }
    }
    // << radgridview-columns-how-to-create-custom-column-editor-example_6_definition_of_customcolumn_class-cs

    // >> radgridview-columns-how-to-create-custom-column-editor-example_7_the_myconverter_class-cs
    public class MyConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            var captain = value as Captain;
            if (String.IsNullOrEmpty(captain.Name))
            {
                return String.Format("{0}", captain.Position);
            }

            return String.Format("{0}, {1}", captain.Name, captain.Position);
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value;
        }
    }
    // << radgridview-columns-how-to-create-custom-column-editor-example_7_the_myconverter_class-cs

    public class Captain
    {
        private string v;
        private Position mF;

        public Captain(string v, Position mF)
        {
            this.v = v;
            this.mF = mF;
        }

        public string Name { get; set; }
        public Position Position { get; set; }

    }
}