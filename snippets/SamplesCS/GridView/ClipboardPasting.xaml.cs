using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Linq;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ClipboardPasting : Window
    {
        public class Company
        {
            public string Name { get; set; }
        }

        public class EFContext
        {
            public List<Company> Companies { get; set; }
        }

        public ClipboardPasting()
        {
            this.InitializeComponent();
        }

        // >> radgridview-clipboard-pasting-example_1_utilizing_pasting_and_pastingcellclipboardcontent_events-cs
        private void radGridView1_Pasting(object sender, GridViewClipboardEventArgs e)
        {
            e.Cancel = true;
        }

        private EFContext context = new EFContext();

        private void radGridView1_PastingCellClipboardContent(object sender, GridViewCellClipboardEventArgs e)
        {
            if (e.Cell.Column.UniqueName == "Company")
            {
                var companyName = e.Value.ToString();
                var company = this.context.Companies.Where(c => c.Name == companyName).FirstOrDefault();
                if (company != null)
                {
                    e.Value = company;
                }
                else
                {
                    e.Cancel = true;
                }
            }
        }
        // << radgridview-clipboard-pasting-example_1_utilizing_pasting_and_pastingcellclipboardcontent_events-cs
    }
}