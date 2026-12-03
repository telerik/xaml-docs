using Telerik.Windows.Controls;
using System.Windows;
using Prism.Modularity;
using Prism.Navigation.Regions;

namespace WpfApplication.SamplesCS.OutlookBar
{
    public partial class HowToHowToUseRadoutlookbarAsAContainerInPrismApplication : Window
    {
        public HowToHowToUseRadoutlookbarAsAContainerInPrismApplication()
        {
            this.InitializeComponent();
        }

        // >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_2-cs
        public void Initialize()
        {
            // Register views here.
            this.regionManager.RegisterViewWithRegion("OutlookBarRegion", () =>
            {
                return new ModuleAView().OutlookBarItem;
            });
        }
        // << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_2-cs

        // >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_3-cs
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            Bootstrapper bootstrapper = new Bootstrapper();
            bootstrapper.Run();
        }
        // << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_3-cs

        // >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_4-cs
        public class ModuleA : IModule
        {
            IUnityContainer container;
            IRegionManager regionManager;

            public ModuleA(IRegionManager regionManager, IUnityContainer container)
            {
                this.regionManager = regionManager;
                this.container = container;
            }

            public void Initialize()
            {
                // Register views here.
            }
        }
        // << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_4-cs

        // >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_6-cs
        public void Initialized()
        {
            // Register views here.
            this.regionManager.RegisterViewWithRegion("OutlookBarRegion", () =>
            {
                return new ModuleAView();
            });
        }
        // << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_6-cs

        // >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_7-cs
        protected override IModuleCatalog GetModuleCatalog()
        {
            ModuleCatalog catalog = new ModuleCatalog();
            catalog.AddModule(typeof(ModuleA.ModuleA));
            return catalog;
        }
        // << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_7-cs

        // >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_8-cs
        public ModuleAView()
        {
            InitializeComponent();
            this.ItemHeader = "ModuleA";
        }

        public string ItemHeader { get; set; }
        // << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_8-cs

        // >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_10-cs
        public ModuleaView()
        {
            this.InitializeComponent();
            this.ItemHeader = "ModuleA";
            Telerik.Windows.Controls.TextSearch.SetText(this, "ModuleA");
        }
        // << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_10-cs

        // >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_13-cs
        public ModuleAView()
        {
            InitializeComponent();
        }
        public RadOutlookBarItem OutlookBarItem
        {
            get
            {
                return this.outlookBarItem1;
            }
        }
        // << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_13-cs

        // >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_14-cs
        public void Initialize()
        {
            // Register views here.
            this.regionManager.RegisterViewWithRegion("OutlookBarRegion", () =>
            {
                return new ModuleAView().OutlookBarItem;
            });
        }
        // << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_14-cs

        // >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_15-cs
        public ModuleAView()
        {
            InitializeComponent();
            this.LayoutRoot.Children.Clear();
        }

        public RadOutlookBarItem OutlookBarItem
        {
            get
            {
                return this.outlookBarItem1;
            }
        }
        // << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_15-cs

    }
}