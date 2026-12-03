using System;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Breadcrumb;

namespace WpfApplication.SamplesCS.Breadcrumb
{
    public partial class History : Window
    {
        RadBreadcrumb radBreadCrumb = new RadBreadcrumb();
        public History()
        {
            this.InitializeComponent();
            // >> radbreadcrumb-history-getting_history_items-cs
            var historyItem = this.radBreadCrumb.HistoryItems[0] as RadBreadcrumbBarItem;
            // << radbreadcrumb-history-getting_history_items-cs
        }


    }
}