using Telerik.Windows.Controls;
using System.Windows;
using System.ComponentModel;
using System.Windows.Controls;
using Telerik.Windows.Controls.Data.PropertyGrid;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public enum Position
    {
        GK,
        DF,
        MF,
        FW
    }

    public class PhoneEditorControl : UserControl
    {
    }

    public partial class FeaturesEditorAttribute : Window
    {
        public FeaturesEditorAttribute()
        {
            this.InitializeComponent();
        }

        // >> radpropertygrid-features-editor-attribute-block_2-cs
        private Player captain;
        public Player Captain
        {
            get
            {
                if (this.captain == null)
                {
                    this.captain = new Player("Pepe Reina", 25, Position.GK, "Spain") { PhoneNumber = new PhoneNumber() { CountryCode = "359", RegionCode = "885", Number = "434343" } };
                }
                return this.captain;
            }
        }
        // << radpropertygrid-features-editor-attribute-block_2-cs

        private class PhoneNumberEditorExample1
        {
            private void OnPropertyChanged(string propertyName) { }

            // >> radpropertygrid-features-editor-attribute-block_3-cs
            private PhoneNumber phoneNumber;
            [Telerik.Windows.Controls.Data.PropertyGrid.Editor(typeof(PhoneEditorControl))]
            public PhoneNumber PhoneNumber
            {
                get
                {
                    return this.phoneNumber;
                }
                set
                {
                    if (this.phoneNumber != value)
                    {
                        this.phoneNumber = value;
                        this.OnPropertyChanged("PhoneNumber");
                    }
                }
            }
            // << radpropertygrid-features-editor-attribute-block_3-cs
        }

        private class PhoneNumberEditorExample2
        {
            private void OnPropertyChanged(string propertyName) { }

            // >> radpropertygrid-features-editor-attribute-block_4-cs
            private PhoneNumber phoneNumber;
            [Telerik.Windows.Controls.Data.PropertyGrid.Editor("EditorAttribute.PhoneEditorControl", @"..\..\bin\Debug\PhoneEditor.dll")]
            public PhoneNumber PhoneNumber
            {
                get
                {
                    return this.phoneNumber;
                }
                set
                {
                    if (this.phoneNumber != value)
                    {
                        this.phoneNumber = value;
                        this.OnPropertyChanged("PhoneNumber");
                    }
                }
            }
            // << radpropertygrid-features-editor-attribute-block_4-cs
        }

        private class PhoneNumberEditorExample3
        {
            private void OnPropertyChanged(string propertyName) { }

            // >> radpropertygrid-features-editor-attribute-block_5-cs
            private PhoneNumber phoneNumber;
            [Telerik.Windows.Controls.Data.PropertyGrid.Editor(typeof(PhoneEditorControl), Telerik.Windows.Controls.Data.PropertyGrid.EditorStyle.DropDown)]
            public PhoneNumber PhoneNumber
            {
                get
                {
                    return this.phoneNumber;
                }
                set
                {
                    if (this.phoneNumber != value)
                    {
                        this.phoneNumber = value;
                        this.OnPropertyChanged("PhoneNumber");
                    }
                }
            }
            // << radpropertygrid-features-editor-attribute-block_5-cs
        }

        private class PhoneNumberEditorExample4
        {
            private void OnPropertyChanged(string propertyName) { }

            // >> radpropertygrid-features-editor-attribute-block_6-cs
            private PhoneNumber phoneNumber;
            [Telerik.Windows.Controls.Data.PropertyGrid.Editor("EditorAttribute.PhoneEditorControl", @"..\..\bin\Debug\PhoneEditor.dll",
            Telerik.Windows.Controls.Data.PropertyGrid.EditorStyle.Modal)]
            public PhoneNumber PhoneNumber
            {
                get
                {
                    return this.phoneNumber;
                }
                set
                {
                    if (this.phoneNumber != value)
                    {
                        this.phoneNumber = value;
                        this.OnPropertyChanged("PhoneNumber");
                    }
                }
            }
            // << radpropertygrid-features-editor-attribute-block_6-cs
        }

        private class NumberEditorExample1
        {
            private void OnPropertyChanged(string propertyName) { }

            // >> radpropertygrid-features-editor-attribute-block_7-cs
            private int number;
            [Telerik.Windows.Controls.Data.PropertyGrid.Editor(typeof(RadNumericUpDown), "Value")]
            public int Number
            {
                get { return this.number; }
                set
                {
                    if (value != this.number)
                    {
                        this.number = value;
                        this.OnPropertyChanged("Number");
                    }
                }
            }
            // << radpropertygrid-features-editor-attribute-block_7-cs
        }

        private class NumberEditorExample2
        {
            private void OnPropertyChanged(string propertyName) { }

            // >> radpropertygrid-features-editor-attribute-block_8-cs
            private int number;
            [Telerik.Windows.Controls.Data.PropertyGrid.Editor("Telerik.Windows.Controls.RadNumericUpDown"
                , @"..\..\bin\Debug\Telerik.Windows.Controls.Input.dll", "Value")]
            public int Number
            {
                get { return this.number; }
                set
                {
                    if (value != this.number)
                    {
                        this.number = value;
                        this.OnPropertyChanged("Number");
                    }
                }
            }
            // << radpropertygrid-features-editor-attribute-block_8-cs
        }

        private class NameEditorExample1
        {
            private void OnPropertyChanged(string propertyName) { }

            // >> radpropertygrid-features-editor-attribute-block_9-cs
            private string name;
            [Telerik.Windows.Controls.Data.PropertyGrid.Editor(typeof(TextBox), "Text", EditorStyle.Modal)]
            public string Name
            {
                get { return this.name; }
                set
                {
                    if (value != this.name)
                    {
                        this.name = value;
                        this.OnPropertyChanged("Name");
                    }
                }
            }
            // << radpropertygrid-features-editor-attribute-block_9-cs
        }

        private class NameEditorExample2
        {
            private void OnPropertyChanged(string propertyName) { }

            // >> radpropertygrid-features-editor-attribute-block_10-cs
            private string name;
            [Telerik.Windows.Controls.Data.PropertyGrid.Editor("System.Windows.Controls.TextBox",
            @"C:\Program Files(x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.0\Profile\Client\PresentationFramework.dll",
                "Text", Telerik.Windows.Controls.Data.PropertyGrid.EditorStyle.Modal)]
            public string Name
            {
                get { return this.name; }
                set
                {
                    if (value != this.name)
                    {
                        this.name = value;
                        this.OnPropertyChanged("Name");
                    }
                }
            }
            // << radpropertygrid-features-editor-attribute-block_10-cs
        }

        // >> radpropertygrid-features-editor-attribute-block_12-cs
        public class PhoneNumber : INotifyPropertyChanged
        {
            private string countryCode;
            public string CountryCode
            {
                get
                {
                    return this.countryCode;
                }
                set
                {
                    if (this.countryCode != value)
                    {
                        this.countryCode = value;
                        this.OnPropertyChanged("CountryCode");
                    }
                }
            }

            private string number;
            public string Number
            {
                get
                {
                    return this.number;
                }
                set
                {
                    if (this.number != value)
                    {
                        this.number = value;
                        this.OnPropertyChanged("Number");
                    }
                }
            }

            private string regionCode;
            public string RegionCode
            {
                get
                {
                    return this.regionCode;
                }
                set
                {
                    if (this.regionCode != value)
                    {
                        this.regionCode = value;
                        this.OnPropertyChanged("RegionCode");
                    }
                }
            }

            public event PropertyChangedEventHandler PropertyChanged;

            private void OnPropertyChanged(string propertyName)
            {
                if (this.PropertyChanged != null)
                    this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        // << radpropertygrid-features-editor-attribute-block_12-cs

        // >> radpropertygrid-features-editor-attribute-block_13-cs
        public class Player : INotifyPropertyChanged
        {
            public event PropertyChangedEventHandler PropertyChanged;

            private string name;
            private int number;
            private Position position;
            private string country;
            private PhoneNumber phoneNumber;

            [Telerik.Windows.Controls.Data.PropertyGrid.Editor(typeof(TextBox), "Text", EditorStyle.Modal)]
            public string Name
            {
                get { return this.name; }
                set
                {
                    if (value != this.name)
                    {
                        this.name = value;
                        this.OnPropertyChanged("Name");
                    }
                }
            }

            [Telerik.Windows.Controls.Data.PropertyGrid.Editor(typeof(RadNumericUpDown), "Value")]
            public int Number
            {
                get { return this.number; }
                set
                {
                    if (value != this.number)
                    {
                        this.number = value;
                        this.OnPropertyChanged("Number");
                    }
                }
            }

            public Position Position
            {
                get { return this.position; }
                set
                {
                    if (value != this.position)
                    {
                        this.position = value;
                        this.OnPropertyChanged("Position");
                    }
                }
            }

            [Telerik.Windows.Controls.Data.PropertyGrid.Editor(typeof(PhoneEditorControl), Telerik.Windows.Controls.Data.PropertyGrid.EditorStyle.DropDown)]
            public PhoneNumber PhoneNumber
            {
                get
                {
                    return this.phoneNumber;
                }
                set
                {
                    if (this.phoneNumber != value)
                    {
                        this.phoneNumber = value;
                        this.OnPropertyChanged("PhoneNumber");
                    }
                }
            }

            public string Country
            {
                get { return this.country; }
                set
                {
                    if (value != this.country)
                    {
                        this.country = value;
                        this.OnPropertyChanged("Country");
                    }
                }
            }

            public Player()
            {

            }

            public Player(string name, int number, Position position, string country)
            {
                this.name = name;
                this.number = number;
                this.position = position;
                this.country = country;
            }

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
        // << radpropertygrid-features-editor-attribute-block_13-cs

    }
}