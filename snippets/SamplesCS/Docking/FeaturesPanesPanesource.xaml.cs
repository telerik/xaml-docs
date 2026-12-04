using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Docking;
using System.Windows;
using System.Collections.ObjectModel;
using System.Linq;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class FeaturesPanesPanesource : Window
    {
        public FeaturesPanesPanesource()
        {
            this.InitializeComponent();
        }
    }
}

namespace WpfApplication.SamplesCS.Docking.PanesourceExample1
{
    // >> raddocking-features-panes-panesource-block_1-cs
    public class ViewModel : ViewModelBase
    {
        private ObservableCollection<RadPane> panes;

        public ViewModel()
        {

        }

        public ObservableCollection<RadPane> Panes
        {
            get
            {
                return this.panes;
            }

            set
            {
                if (this.panes != value)
                {
                    this.panes = value;
                    this.OnPropertyChanged(() => this.Panes);
                }
            }
        }
    }
    // << raddocking-features-panes-panesource-block_1-cs
}

namespace WpfApplication.SamplesCS.Docking.PanesourceExample2
{
    // >> raddocking-features-panes-panesource-block_2-cs
    public class ViewModel : ViewModelBase
    {
        private ObservableCollection<RadPane> panes;

        public ViewModel()
        {
            this.Panes = new ObservableCollection<RadPane>()
                {
                    new RadPane() { Header = "Pane 1" },
                    new RadPane() { Header = "Pane 2" },
                    new RadPane() { Header = "Pane 3" }
                };
        }

        public ObservableCollection<RadPane> Panes
        {
            get
            {
                return this.panes;
            }

            set
            {
                if (this.panes != value)
                {
                    this.panes = value;
                    this.OnPropertyChanged(() => this.Panes);
                }
            }
        }
    }
    // << raddocking-features-panes-panesource-block_2-cs
}

namespace WpfApplication.SamplesCS.Docking.PanesourceExample4
{
    // >> raddocking-features-panes-panesource-block_4-cs
    public class ViewModel : ViewModelBase
    {
        private ObservableCollection<RadPane> panes;

        public ViewModel()
        {
            this.Panes = new ObservableCollection<RadPane>()
                {
                    new RadPane() { Header = "Bottom Pane 1", Tag = "Bottom" },
                    new RadPane() { Header = "Bottom Pane 2", Tag = "Bottom" },
                    new RadPane() { Header = "Left Pane", Tag = "Left" }
                };
        }

        public ObservableCollection<RadPane> Panes
        {
            get
            {
                return this.panes;
            }

            set
            {
                if (this.panes != value)
                {
                    this.panes = value;
                    this.OnPropertyChanged(() => this.Panes);
                }
            }
        }
    }
    // << raddocking-features-panes-panesource-block_4-cs
}

namespace WpfApplication.SamplesCS.Docking.PanesourceExample6
{
    // >> raddocking-features-panes-panesource-block_6-cs
    public class CustomDockingPanesFactory : DockingPanesFactory
    {

    }
    // << raddocking-features-panes-panesource-block_6-cs
}

namespace WpfApplication.SamplesCS.Docking
{
    // >> raddocking-features-panes-panesource-block_7-cs
    public class CustomDockingPanesFactory : DockingPanesFactory
    {
        protected override void AddPane(Telerik.Windows.Controls.RadDocking radDocking, Telerik.Windows.Controls.RadPane pane)
        {
            var tag = pane.Tag.ToString();
            var paneGroup = radDocking.SplitItems.ToList().FirstOrDefault(i => i.Control.Name.Contains(tag)) as RadPaneGroup;

            if (paneGroup != null)
            {
                paneGroup.Items.Add(pane);
            }
            else
            {
                base.AddPane(radDocking, pane);
            }
        }
    }
    // << raddocking-features-panes-panesource-block_7-cs
}