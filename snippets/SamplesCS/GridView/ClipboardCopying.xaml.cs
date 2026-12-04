using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ClipboardCopying : Window
    {
        private RadGridView radGridView;
        public ClipboardCopying()
        {
            this.InitializeComponent();

            // >> radgridview-clipboard-copying-example_1_setting_the_clipboardcopymode_in_code-cs
            this.radGridView.ClipboardCopyMode = GridViewClipboardCopyMode.Cells |
            GridViewClipboardCopyMode.Header;
            // << radgridview-clipboard-copying-example_1_setting_the_clipboardcopymode_in_code-cs
        }



        // >> radgridview-clipboard-copying-example_3_the_copyingcellclipboardcontent_event-cs
        private void radGridView_CopyingCellClipboardContent(object sender, GridViewCellClipboardEventArgs e)
        {
            if (e.Cell.Column.UniqueName == "FullName")
            {
                var person = e.Cell.Item as Person;
                e.Value = string.Format("{0} {1} {2}", person.FirstName, person.MiddleName, person.LastName);
            }
        }
        // << radgridview-clipboard-copying-example_3_the_copyingcellclipboardcontent_event-cs

        public class Person
        {
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public string LastName { get; set; }
        }
    }
}