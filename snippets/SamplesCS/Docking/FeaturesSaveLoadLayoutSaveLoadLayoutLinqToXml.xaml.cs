using Telerik.Windows.Controls;
using System.Windows;
using System.IO;
using System.Xml.Linq;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class FeaturesSaveLoadLayoutSaveLoadLayoutLinqToXml : Window
    {
        public FeaturesSaveLoadLayoutSaveLoadLayoutLinqToXml()
        {
            this.InitializeComponent();
        }

        // >> raddocking-features-save-load-layout-save-load-layout-linq-to-xml-block_2-cs
        private XElement dockingLayout;

        private void OnSaveLayoutButtonClick(object sender, RoutedEventArgs e)
        {
            this.dockingLayout = this.GetXLayoutAsElement();
        }

        private XElement GetXLayoutAsElement()
        {
            var destinationStream = new MemoryStream();
            this.radDocking.SaveLayout(destinationStream);
            destinationStream.Seek(0, SeekOrigin.Begin);

            return XElement.Load(destinationStream);
        }
        // << raddocking-features-save-load-layout-save-load-layout-linq-to-xml-block_2-cs

        // >> raddocking-features-save-load-layout-save-load-layout-linq-to-xml-block_3-cs
        private void OnLoadLayoutButtonClick(object sender, RoutedEventArgs e)
        {
            MemoryStream sourceAsStream = new MemoryStream();
            this.dockingLayout.Save(sourceAsStream);
            sourceAsStream.Seek(0, SeekOrigin.Begin);
            this.radDocking.LoadLayout(sourceAsStream);
        }
        // << raddocking-features-save-load-layout-save-load-layout-linq-to-xml-block_3-cs
    }
}