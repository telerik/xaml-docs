using System;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.TimeSpanPicker;
using static System.Net.Mime.MediaTypeNames;

namespace WpfApplication.SamplesCS.TimeSpanPicker
{
    public partial class FeaturesTextEditing : Window
    {
        public FeaturesTextEditing()
        {
            this.InitializeComponent();

        }
        // >> radtimespanpicker-features-text-editing-block_1-xaml
        private void RadTimeSpanPicker_ValueEditing(object sender, ValueEditingEventArgs e)
        {
            if (e.NewValue.HasValue)
            {
                if (e.SpinAction != SpinAction.None)
                {
                    int spinStepMultiplier = (e.SpinAction == SpinAction.KeyUp || e.SpinAction == SpinAction.MouseWheelUp) ? 1 : -1;
                    switch (e.SectionType)
                    {
                        case EditSectionType.Hours:
                            e.NewValue = ((TimeSpan)e.CurrentValue).Add(TimeSpan.FromHours(5 * spinStepMultiplier));
                            break;
                        case EditSectionType.Days:
                            e.NewValue = ((TimeSpan)e.CurrentValue).Add(TimeSpan.FromDays(2 * spinStepMultiplier));
                            break;
                        default:
                            return;
                    }
                }
            }
        }
        // << radtimespanpicker-features-text-editing-block_1-xaml

        // >> radtimespanpicker-features-text-editing-block_2-xaml
        private void RadTimeSpanPicker_ValueEditing2(object sender, ValueEditingEventArgs e)
        {
            if (e.NewValue.HasValue)
            {
                e.NewValue = this.CoerceTimeSpanValue(e.NewValue.Value);
            }
        }

        private TimeSpan CoerceTimeSpanValue(TimeSpan newTimeSpan)
        {
            TimeSpan minValue = new TimeSpan(2, 15, 20, 20, 100);
            TimeSpan maxValue = new TimeSpan(20, 25, 30, 35, 500);

            if (newTimeSpan > maxValue)
            {
                return maxValue;
            }
            else if (newTimeSpan < minValue)
            {
                return minValue;
            }
            return newTimeSpan;
        }
        // << radtimespanpicker-features-text-editing-block_2-xaml
    }
}