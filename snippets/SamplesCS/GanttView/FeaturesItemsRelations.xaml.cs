using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Controls.GanttView;

namespace WpfApplication.SamplesCS.GanttView
{
    public partial class FeaturesItemsRelations : Window
    {
        public FeaturesItemsRelations()
        {
            this.InitializeComponent();
        }

        private void CreateTaskRelations()
        {
            DateTime date = DateTime.Now;
            // >> radganttview-features-items-relations-block_1-cs
            var task1 = new GanttTask(date, date.AddDays(1), "task 1");
            var task2 = new GanttTask(date.AddDays(1), date.AddDays(1).AddHours(15), "task 2");

            task2.Dependencies.Add(new Dependency() { FromTask = task1 });
            // << radganttview-features-items-relations-block_1-cs
        }
    }
}