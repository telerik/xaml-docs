using System;
using System.ComponentModel;
using System.Windows;
using Telerik.Windows.Controls;
using static WpfApplication.SamplesCS.GridView.FilteringHowToHowtoFilterACustomType;

namespace FilteringHowToFilterACustomType.DummyNamespace1
{
    public interface IEquatable<Person>
    {
    }

    // >> radgridview-filtering-how-to-howto-filter-a-custom-type-example_6_adding_the_typeconverter_attribute-cs
    [TypeConverter(typeof(PersonConverter))]
    public class Person : IEquatable<Person>
    {
        // ...
    }
    // << radgridview-filtering-how-to-howto-filter-a-custom-type-example_6_adding_the_typeconverter_attribute-cs
}

namespace FilteringHowToFilterACustomType.DummyNamespace2
{
    // >> radgridview-filtering-how-to-howto-filter-a-custom-type-example_1_the_person_class-cs
    public class Person
    {
        private readonly string name;
        private int age;

        public string Name
        {
            get { return this.name; }
        }

        public int Age
        {
            get { return this.age; }
            set { this.age = value; }
        }

        public Person(string name)
        {
            this.name = name;
        }
    }
    // << radgridview-filtering-how-to-howto-filter-a-custom-type-example_1_the_person_class-cs
}

namespace FilteringHowToFilterACustomType.DummyNamespace3
{
    public class Person : IEquatable<Person>
    {
        private readonly string name;
        private int age;

        public string Name
        {
            get { return this.name; }
        }

        public int Age
        {
            get { return this.age; }
            set { this.age = value; }
        }

        // >> radgridview-filtering-how-to-howto-filter-a-custom-type-example_7_comparison_operators_override-cs
        public static bool operator <(Person left, Person right)
        {
            return left.Age < right.Age;
        }

        public static bool operator <=(Person left, Person right)
        {
            return left.Age <= right.Age;
        }

        public static bool operator >(Person left, Person right)
        {
            return left.Age > right.Age;
        }

        public static bool operator >=(Person left, Person right)
        {
            return left.Age >= right.Age;
        }
        // << radgridview-filtering-how-to-howto-filter-a-custom-type-example_7_comparison_operators_override-cs

        // >> radgridview-filtering-how-to-howto-filter-a-custom-type-example_3_equals_and_gethashcode_overrides-cs
        public override bool Equals(object obj)
        {
            return ((IEquatable<Person>)this).Equals(obj as Person);
        }

        public override int GetHashCode()
        {
            return this.Name.GetHashCode() ^ this.Age.GetHashCode();
        }
        // << radgridview-filtering-how-to-howto-filter-a-custom-type-example_3_equals_and_gethashcode_overrides-cs

        // >> radgridview-filtering-how-to-howto-filter-a-custom-type-example_4_tostring_override-cs
        public override string ToString()
        {
            return this.Name;
        }

        public bool Equals(Person other)
        {
            if (other == null)
            {
                return false;
            }

            return StringComparer.Ordinal.Equals(this.Name, other.Name);
        }
        // << radgridview-filtering-how-to-howto-filter-a-custom-type-example_4_tostring_override-cs
    }
}

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FilteringHowToHowtoFilterACustomType : Window
    {
        public FilteringHowToHowtoFilterACustomType()
        {
            this.InitializeComponent();
        }        

        // >> radgridview-filtering-how-to-howto-filter-a-custom-type-example_2_iequatable_implementation-cs
        public class Person : IEquatable<Person>
        {
            private readonly string name;
            private int age;

            public string Name
            {
                get { return this.name; }
            }

            public int Age
            {
                get { return this.age; }
                set { this.age = value; }
            }

            public Person(string name)
            {
                this.name = name;
            }

            bool IEquatable<Person>.Equals(Person other)
            {
                if (other == null)
                {
                    return false;
                }

                return StringComparer.Ordinal.Equals(this.Name, other.Name);
            }
        }
        // << radgridview-filtering-how-to-howto-filter-a-custom-type-example_2_iequatable_implementation-cs

      
        // >> radgridview-filtering-how-to-howto-filter-a-custom-type-example_5_custom_typeconverter-cs
        public class PersonConverter : System.ComponentModel.TypeConverter
        {
            public override bool CanConvertFrom(System.ComponentModel.ITypeDescriptorContext context, Type sourceType)
            {
                if (sourceType == typeof(string))
                {
                    return true;
                }

                return base.CanConvertFrom(context, sourceType);
            }

            public override object ConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value)
            {
                var stringValue = value as string;
                if (stringValue != null)
                {
                    return new Person(stringValue);
                }

                return base.ConvertFrom(context, culture, value);
            }

            public override bool CanConvertTo(System.ComponentModel.ITypeDescriptorContext context, Type destinationType)
            {
                if (destinationType == typeof(string))
                {
                    return true;
                }

                return base.CanConvertTo(context, destinationType);
            }

            public override object ConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, Type destinationType)
            {
                if (destinationType == typeof(string))
                {
                    return ((Person)value).ToString();
                }

                return base.ConvertTo(context, culture, value, destinationType);
            }
        }
        // << radgridview-filtering-how-to-howto-filter-a-custom-type-example_5_custom_typeconverter-cs
    }
}