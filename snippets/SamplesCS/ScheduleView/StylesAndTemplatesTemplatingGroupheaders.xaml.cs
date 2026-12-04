using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using System.Windows.Data;
using System.Windows.Controls;
using System;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class StylesAndTemplatesTemplatingGroupheaders : Window
    {
        public StylesAndTemplatesTemplatingGroupheaders()
        {
            this.InitializeComponent();
        }
    }
    // >> radscheduleview-styles-and-templates-templating-groupheaders-block_4-cs
    public class EmployeeResource : Resource
    {
        public string Photo { get; set; }
        public Brush Brush { get; set; }
    }
    // << radscheduleview-styles-and-templates-templating-groupheaders-block_4-cs

    // >> radscheduleview-styles-and-templates-templating-groupheaders-block_6-cs
    public class CustomGroupHeaderContentTemplateSelector : ScheduleViewDataTemplateSelector
    {
        public DataTemplate HorizontalTemplate { set; get; }
        public DataTemplate VerticalTemplate { set; get; }
        public DataTemplate HorizontalResourceTemplate { set; get; }
        public DataTemplate VerticalResourceTemplate { set; get; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container, ViewDefinitionBase activeViewDeifinition)
        {
            CollectionViewGroup cvg = item as CollectionViewGroup;
            if (cvg != null && cvg.Name is IResource)
            {
                if (activeViewDeifinition.GetOrientation() == Orientation.Vertical)
                {
                    if (this.HorizontalResourceTemplate != null)
                    {
                        return this.HorizontalResourceTemplate;
                    }
                }
                else
                {
                    if (this.VerticalResourceTemplate != null)
                    {
                        return this.VerticalResourceTemplate;
                    }
                }
            }

            if (cvg != null && cvg.Name is DateTime)
            {
                if (activeViewDeifinition.GetOrientation() == Orientation.Vertical)
                {
                    return this.HorizontalTemplate;
                }
                else
                {
                    return this.VerticalTemplate;
                }
            }
            return base.SelectTemplate(item, container, activeViewDeifinition);
        }
    }
    // << radscheduleview-styles-and-templates-templating-groupheaders-block_6-cs
}