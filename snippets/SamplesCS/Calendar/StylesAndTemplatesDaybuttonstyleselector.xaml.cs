using System;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Calendar;

namespace WpfApplication.SamplesCS.Calendar
{
    public partial class StylesAndTemplatesDaybuttonstyleselector : Window
    {
        public StylesAndTemplatesDaybuttonstyleselector()
        {
            this.InitializeComponent();
        }

        // >> radcalendar-styles-and-templates-daybuttonstyleselector-block_1-cs
        public class DayButtonStyleSelector : StyleSelector
        {
        }
        // << radcalendar-styles-and-templates-daybuttonstyleselector-block_1-cs
        void NewSelectorMethod()
        {

        }


    }
    namespace SubNameSpace
    {
        // >> radcalendar-styles-and-templates-daybuttonstyleselector-block_2-cs
        public class DayButtonStyleSelector : StyleSelector
        {
            public Style SpecialStyleMonday { get; set; }
        }
        // << radcalendar-styles-and-templates-daybuttonstyleselector-block_2-cs
    }
    // >> radcalendar-styles-and-templates-daybuttonstyleselector-block_3-cs
    public class DayButtonStyleSelector : StyleSelector
    {
        public Style SpecialStyleMonday { get; set; }

        public override Style SelectStyle(object item, DependencyObject container)
        {
            CalendarButtonContent content = item as CalendarButtonContent;
            if (content != null)
            {
                if (content.Date.DayOfWeek == DayOfWeek.Monday && content.ButtonType == CalendarButtonType.Date)
                {
                    return SpecialStyleMonday;
                }
            }
            return base.SelectStyle(item, container);
        }
    }
    // << radcalendar-styles-and-templates-daybuttonstyleselector-block_3-cs
}