using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.GanttView;
using Telerik.Windows.Core;

namespace WpfApplication.SamplesCS.GanttView
{
    public partial class FeaturesItemsHighlighting : Window
    {
        public FeaturesItemsHighlighting()
        {
            this.InitializeComponent();
        }

        // >> radganttview-features-items-highlighting-block_1-cs
        public class MyViewModel : PropertyChangedBase
        {
            private ObservableCollection<GanttTask> tasks;

            public ObservableCollection<GanttTask> Tasks
            {
                //...
                get;
                set;
            }

            private ObservableCollection<GanttTask> highlightedTasks;

            public ObservableCollection<GanttTask> HighlightedTasks
            {
                get
                {
                    return highlightedTasks;
                }
                set
                {
                    highlightedTasks = value;
                    OnPropertyChanged(() => HighlightedTasks);
                }
            }
            //...
        }
        // << radganttview-features-items-highlighting-block_1-cs

        private class Scope2
        {
            public class MyViewModel
            {
                public ObservableCollection<GanttTask> Tasks { get; set; }

                public ObservableCollection<GanttTask> HighlightedTasks { get; set; }

                // >> radganttview-features-items-highlighting-block_2-cs
                public MyViewModel()
                {
                    //...
                    this.HighlightedTasks = new ObservableCollection<GanttTask>() { Tasks[0], Tasks[2] };
                }
                // << radganttview-features-items-highlighting-block_2-cs
            }
        }
    }
}