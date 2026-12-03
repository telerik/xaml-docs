using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsColumntypesColumnTypesHyperlinkColumn : Window
    {
        public ColumnsColumntypesColumnTypesHyperlinkColumn()
        {
            this.InitializeComponent();
        }

        // >> radgridview-columns-columntypes-column-types-hyperlink-column-example_1_the_club_class-cs
        public class Club : ViewModelBase
        {
            private string name;
            public string Name
            {
                get { return this.name; }
                set
                {
                    if (value != this.name)
                    {
                        this.name = value;
                        this.OnPropertyChanged("Name");
                    }
                }
            }

            private string teamUrl;
            public string TeamUrl
            {
                get { return this.teamUrl; }
                set
                {
                    if (value != this.teamUrl)
                    {
                        this.teamUrl = value;
                        this.OnPropertyChanged("TeamUrl");
                    }
                }
            }
        }
        // << radgridview-columns-columntypes-column-types-hyperlink-column-example_1_the_club_class-cs
    }
}