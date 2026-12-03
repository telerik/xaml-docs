using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Controls.Diagrams.Ribbon;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class ExtensionsDiagramribbonDiagramribbonOverview : Window
    {
        public ExtensionsDiagramribbonDiagramribbonOverview()
        {
            this.InitializeComponent();
        }

        // >> raddiagram-extensions-diagramribbon-diagramribbon-overview-example_3_add_radribbontab_programmatically-cs
        public void MainWindow()
        {
            InitializeComponent();
            RadRibbonTab newTab = new RadRibbonTab();
            newTab.Header = "New Tab";
            newTab.Items.Add(new RadRibbonGroup() { Header = "New Group" });
            diagramRibbon.AdditionalTabs.Add(newTab);
        }
        // << raddiagram-extensions-diagramribbon-diagramribbon-overview-example_3_add_radribbontab_programmatically-cs

        // >> raddiagram-extensions-diagramribbon-diagramribbon-overview-example_5_add_radribbongroup_programmatically-cs
        public void AddNewGroup()
        {
            RadRibbonButton button = new RadRibbonButton();
            button.Content = "My Button";
            button.Foreground = Brushes.White;
            button.Background = new SolidColorBrush((Color)(ColorConverter.ConvertFromString("#2A579A")));
            button.VerticalContentAlignment = VerticalAlignment.Center;

            RadRibbonGroup newGroup = new RadRibbonGroup();
            newGroup.Name = "new_group";
            newGroup.Header = "Group Name";
            newGroup.Items.Add(button);
            newGroup.SetValue(DiagramRibbonExtensions.RibbonTabHeaderProperty, "Home");

            this.diagramRibbon.AdditionalGroups.Add(newGroup);
        }
        // << raddiagram-extensions-diagramribbon-diagramribbon-overview-example_5_add_radribbongroup_programmatically-cs
    }
}