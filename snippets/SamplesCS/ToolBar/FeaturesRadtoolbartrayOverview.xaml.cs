using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.ToolBar2
{
    public partial class FeaturesRadtoolbartrayOverview : Window
    {
        public FeaturesRadtoolbartrayOverview()
        {
            this.InitializeComponent();
        }
    }

    // >> radtoolbar-features-radtoolbartray-overview-block_4-cs
    public class ToolBarButtonViewModel
    {
        public string Content { get; set; }
    }

    public class ToolBarModel
    {
        public ToolBarModel()
        {
            this.ItemModels = new ObservableCollection<ToolBarButtonViewModel>();
        }

        public ObservableCollection<ToolBarButtonViewModel> ItemModels { get; set; }

        public int Band { get; set; }

        public int BandIndex { get; set; }
    }

    public class MainViewModel
    {
        private ObservableCollection<ToolBarModel> toolBarModels;

        public ObservableCollection<ToolBarModel> ToolBarModels
        {
            get
            {
                if (this.toolBarModels == null)
                {
                    this.toolBarModels = this.CreateToolBarModels();
                }

                return toolBarModels;
            }
        }

        private ObservableCollection<ToolBarModel> CreateToolBarModels()
        {
            return new ObservableCollection<ToolBarModel>()
                                        {
                                            new ToolBarModel()
                                            {
                                                BandIndex = 1,
                                                ItemModels = new ObservableCollection<ToolBarButtonViewModel>()
                                                {
                                                    new ToolBarButtonViewModel() {Content = "Button 1"},
                                                    new ToolBarButtonViewModel() {Content = "Button 2"},
                                                    new ToolBarButtonViewModel() {Content = "Button 2"},
                                                },
                                            },

                                            new ToolBarModel()
                                            {
                                                BandIndex = 0,
                                                ItemModels = new ObservableCollection<ToolBarButtonViewModel>()
                                                {
                                                    new ToolBarButtonViewModel() {Content = "Button 4"},
                                                    new ToolBarButtonViewModel() {Content = "Button 5"},
                                                    new ToolBarButtonViewModel() {Content = "Button 6"},
                                                },
                                            },

                                            new ToolBarModel()
                                            {
                                                Band = 2,
                                                ItemModels = new ObservableCollection<ToolBarButtonViewModel>()
                                                {
                                                    new ToolBarButtonViewModel() {Content = "Button 7"},
                                                    new ToolBarButtonViewModel() {Content = "Button 8"},
                                                },
                                            },
                                            new ToolBarModel()
                                            {
                                                Band = 1,
                                                ItemModels = new ObservableCollection<ToolBarButtonViewModel>()
                                                {
                                                    new ToolBarButtonViewModel() {Content = "Button 9"},
                                                    new ToolBarButtonViewModel() {Content = "Button 10"},
                                                },
                                            },
                                        };
        }
    }
    // << radtoolbar-features-radtoolbartray-overview-block_4-cs


}