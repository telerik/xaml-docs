//using Telerik.Windows.Controls;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class FeaturesTypeconverterSupport : Window
    {
        public FeaturesTypeconverterSupport()
        {
            this.InitializeComponent();
        }

        // >> radpropertygrid-features-typeconverter-support-block_1-cs
        public class Club
        {
            private string name;
            private Player captain;

            public string Name
            {
                get { return this.name; }
                set
                {
                    if (value != this.name)
                    {
                        this.name = value;
                    }
                }
            }

            [TypeConverter(typeof(PlayerTypeConverter))]
            public Player Captain
            {
                get { return captain; }
                set
                {
                    captain = value;
                }
            }


            public Club()
            {

            }

            public Club(string name, Player captain)
            {
                this.name = name;
                this.captain = captain;
            }
        }

        public class Player
        {
            private string name;
            private double height;

            public string Name
            {
                get { return this.name; }
                set
                {
                    if (value != this.name)
                    {
                        this.name = value;
                    }
                }
            }

            public double Height
            {
                get { return this.height; }
                set
                {
                    if (value != this.height)
                    {
                        this.height = value;
                    }
                }
            }

            public Player()
            {

            }

            public Player(string name, double height)
            {
                this.name = name;
                this.height = height;
            }
        }
        // << radpropertygrid-features-typeconverter-support-block_1-cs

        // >> radpropertygrid-features-typeconverter-support-block_2-cs
        public class PlayerTypeConverter : TypeConverter
        {
            public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
            {
                return true;
            }

            public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
            {
                return true;
            }

            public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
            {

                return new StandardValuesCollection(new string[] { "Mark Wright", "Ian Rush", "John Barnes",
                    "Paul Ince", "Jamie Redknapp", "Sami Hyypia", "Steven Gerrard ", "Jordan Henderson" });
            }
        }
        // << radpropertygrid-features-typeconverter-support-block_2-cs

        // >> radpropertygrid-features-typeconverter-support-block_3-cs
        public class PlayerTypeConverter1 : TypeConverter
        {
            private const double inchesToCentimetres = 2.54;
            private const double centimetresToInches = 0.3937008;

            public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
            {
                if (sourceType == typeof(string))
                {
                    return true;
                }

                return base.CanConvertFrom(context, sourceType);
            }

            public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
            {
                if (destinationType == typeof(string))
                {
                    return true;
                }

                return base.CanConvertTo(context, destinationType);
            }

            public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
            {
                if (!(value is string))
                {
                    return base.ConvertFrom(context, culture, value);
                }

                string val = (string)value;

                string measure = val.Substring(val.Length - 2, 2).ToLower();
                string dispValue = val.Substring(0, val.Length - 2);
                double disp = double.Parse(dispValue);

                if (measure.ToLower() == "ft")
                {
                    return disp;
                }
                else
                {
                    return disp * centimetresToInches;
                }
            }

            public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
            {
                if (!(destinationType == typeof(string)))
                {
                    return base.ConvertTo(context, culture, value, destinationType);
                }

                RegionInfo regionInfo = new RegionInfo(culture.LCID);
                bool metric = regionInfo.IsMetric;

                if (metric)
                {
                    return string.Format("{0:F0}cm", (value as Player).Height);
                }
                else
                {
                    double inches = (value as Player).Height * inchesToCentimetres;

                    return string.Format("{0:F0}ft", inches);
                }
            }
        }
        // << radpropertygrid-features-typeconverter-support-block_3-cs

    }
}