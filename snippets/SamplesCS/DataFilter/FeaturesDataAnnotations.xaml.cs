using Telerik.Windows.Controls;
using System.Windows;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WpfApplication.SamplesCS.DataFilter
{
    public partial class FeaturesDataAnnotations : Window
    {
        public FeaturesDataAnnotations()
        {
            this.InitializeComponent();
        }

        // >> raddatafilter-features-data-annotations-defining_class_person-cs
        public class Person
        {
            [Display(AutoGenerateFilter = false)]
            public string Name
            {
                get;
                set;
            }
            [Display(ShortName = "Company's Name")]
            public string CompanyName
            {
                get;
                set;
            }
            public string Title
            {
                get;
                set;
            }
        }
        // << raddatafilter-features-data-annotations-defining_class_person-cs

        // >> raddatafilter-features-data-annotations-setting_a_property_to_not_be_displayed-cs
        [Browsable(false)]
        [Display(ShortName = "Company's Address")]
        public string CompanyAddress
        {
            get;
            set;
        }
        // << raddatafilter-features-data-annotations-setting_a_property_to_not_be_displayed-cs
    }
}