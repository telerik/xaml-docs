using Telerik.Windows.Controls;
using System.Windows;
using System.IO;
using System.IO.IsolatedStorage;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class FeaturesSaveLoadLayoutOverview : Window
    {
        public FeaturesSaveLoadLayoutOverview()
        {
            this.InitializeComponent();
        }

        // >> raddocking-features-save-load-layout-overview-block_3-cs
        private string SaveLayout()
        {
            string xml;
            // Save your layout for example in the isolated storage.
            using (IsolatedStorageFile storage = IsolatedStorageFile.GetUserStoreForApplication())
            {
                using (var isoStream = storage.OpenFile("RadDocking_Layout.xml", FileMode.Create))
                {
                    this.radDocking.SaveLayout(isoStream);
                    isoStream.Seek(0, SeekOrigin.Begin);
                    StreamReader reader = new StreamReader(isoStream);
                    xml = reader.ReadToEnd();
                }
            }
            // Return the generated XML
            return xml;
        }
        // << raddocking-features-save-load-layout-overview-block_3-cs

        // >> raddocking-features-save-load-layout-overview-block_5-cs
        private void LoadLayout()
        {
            // Load your layout from the isolated storage.
            using (IsolatedStorageFile storage = IsolatedStorageFile.GetUserStoreForApplication())
            {
                using (var isoStream = storage.OpenFile("RadDocking_Layout.xml", FileMode.Open))
                {
                    this.radDocking.LoadLayout(isoStream);
                }
            }
        }
        // << raddocking-features-save-load-layout-overview-block_5-cs

        // >> raddocking-features-save-load-layout-overview-block_7-cs
        public void SaveLayout(Stream destination, bool raiseEventsIfNoSerializationTag)
        {

        }
        // << raddocking-features-save-load-layout-overview-block_7-cs
    }
}

namespace WpfApplication.SamplesCS.Docking.SaveLoadLayoutOverviewExample4
{
    public class FeaturesSaveLoadLayoutOverviewAssemblyStore
    {
        private RadDocking radDocking = new RadDocking();

        // >> raddocking-features-save-load-layout-overview-block_4-cs
        private string SaveLayout()
        {
            string xml;
            // Save your layout for example in the isolated storage.
            using (IsolatedStorageFile storage = IsolatedStorageFile.GetUserStoreForAssembly())
            {
                using (var isoStream = storage.OpenFile("RadDocking_Layout.xml", FileMode.Create))
                {
                    this.radDocking.SaveLayout(isoStream);
                    isoStream.Seek(0, SeekOrigin.Begin);
                    StreamReader reader = new StreamReader(isoStream);
                    xml = reader.ReadToEnd();
                }
            }
            // Return the generated XML
            return xml;
        }
        // << raddocking-features-save-load-layout-overview-block_4-cs
    }
}

namespace WpfApplication.SamplesCS.Docking.SaveLoadLayoutOverviewExample6
{
    public class FeaturesSaveLoadLayoutOverviewAssemblyLoad
    {
        private RadDocking radDocking = new RadDocking();

        // >> raddocking-features-save-load-layout-overview-block_6-cs
        private void LoadLayout()
        {
            // Load your layout from the isolated storage.
            using (IsolatedStorageFile storage = IsolatedStorageFile.GetUserStoreForAssembly())
            {
                using (var isoStream = storage.OpenFile("RadDocking_Layout.xml", FileMode.Open))
                {
                    this.radDocking.LoadLayout(isoStream);
                }
            }
        }
        // << raddocking-features-save-load-layout-overview-block_6-cs
    }
}