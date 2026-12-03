using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Breadcrumb
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
            // >> radbreadcrumb-getting-started-block_2-cs
            RadBreadcrumb radBreadcrumb1 = new RadBreadcrumb();
            radBreadcrumb1.Header = "Breadcrumb Header";
            radBreadcrumb1.HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch;
            radBreadcrumb1.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            // << radbreadcrumb-getting-started-block_2-cs
        }


        private void GettingStartedMethod()
        {

            // >> radbreadcrumb-getting-started-block_4-cs
            RadBreadcrumbItem item1 = new RadBreadcrumbItem() { Header = "BreadcrumbItem 1", DropDownHeader = "DropDownItem 1" };
            item1.Items.Add(new RadBreadcrumbItem() { Header = "BreadcrumbItem 1.1", DropDownHeader = "DropDownItem 1.1" });
            item1.Items.Add(new RadBreadcrumbItem() { Header = "BreadcrumbItem 1.2", DropDownHeader = "DropDownItem 1.2" });
            item1.Items.Add(new RadBreadcrumbItem() { Header = "BreadcrumbItem 1.3", DropDownHeader = "DropDownItem 1.3" });
            breadcrumb.Items.Add(item1);
            RadBreadcrumbItem item2 = new RadBreadcrumbItem() { Header = "BreadcrumbItem 2", DropDownHeader = "DropDownItem 2" };
            item2.Items.Add(new RadBreadcrumbItem() { Header = "BreadcrumbItem 2.1", DropDownHeader = "DropDownItem 2.1" });
            item2.Items.Add(new RadBreadcrumbItem() { Header = "BreadcrumbItem 2.2", DropDownHeader = "DropDownItem 2.2" });
            item2.Items.Add(new RadBreadcrumbItem() { Header = "BreadcrumbItem 2.3", DropDownHeader = "DropDownItem 2.3" });
            breadcrumb.Items.Add(item2);
            RadBreadcrumbItem item3 = new RadBreadcrumbItem() { Header = "BreadcrumbItem 3", DropDownHeader = "DropDownItem 3" };
            breadcrumb.Items.Add(item3);
            // << radbreadcrumb-getting-started-block_4-cs

            // >> radbreadcrumb-getting-started-block_5-cs
            breadcrumb.Items.Remove(item2);
            // << radbreadcrumb-getting-started-block_5-cs

            // >> radbreadcrumb-getting-started-block_7-cs
            breadcrumb.IsLinearMode = true;
            // << radbreadcrumb-getting-started-block_7-cs

            // >> radbreadcrumb-getting-started-block_9-cs
            breadcrumb.HistorySize = 15;
            // << radbreadcrumb-getting-started-block_9-cs
        }
    }
}