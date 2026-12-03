using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.Sparkline
{
    public partial class GettingStartedSparklineGettingStartedTypes : Window
    {
        public GettingStartedSparklineGettingStartedTypes()
        {
            this.InitializeComponent();
        }
    }
    // >> radsparkline-getting-started-sparkline-getting-started-types-block_1-cs
    public class MyCost
    {
        public double Cost { get; set; }
        public double UnitCost { get; set; }
    }

    public class ViewModel
    {
        private ObservableCollection<MyCost> costs;

        public ObservableCollection<MyCost> Costs
        {
            get
            {
                if (this.costs == null)
                {
                    this.costs = new ObservableCollection<MyCost>()
                                {
                                    new MyCost() { Cost = 1, UnitCost = 2},
                                    new MyCost() { Cost = 2, UnitCost = 4},
                                    new MyCost() { Cost = 3, UnitCost = 6 },
                                    new MyCost() { Cost = 4, UnitCost = 4},
                                    new MyCost() { Cost = 5, UnitCost = -1},
                                };
                }

                return this.costs;
            }
        }
    }
    // << radsparkline-getting-started-sparkline-getting-started-types-block_1-cs
}