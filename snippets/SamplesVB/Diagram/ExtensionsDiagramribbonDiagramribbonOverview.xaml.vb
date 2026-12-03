Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Controls.Diagrams.Ribbon

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class ExtensionsDiagramribbonDiagramribbonOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-extensions-diagramribbon-diagramribbon-overview-example_3_add_radribbontab_programmatically-vb
        Public Sub MainWindow()
            Me.InitializeComponent()
            Dim newTab As RadRibbonTab = New RadRibbonTab()
            newTab.Header = "New Tab"
            newTab.Items.Add(New RadRibbonGroup() With {
                .Header = "New Group"
            })
            Me.diagramRibbon.AdditionalTabs.Add(newTab)
        End Sub
        ' << raddiagram-extensions-diagramribbon-diagramribbon-overview-example_3_add_radribbontab_programmatically-vb

        ' >> raddiagram-extensions-diagramribbon-diagramribbon-overview-example_5_add_radribbongroup_programmatically-vb
        Public Sub AddNewGroup()
            Dim button As RadRibbonButton = New RadRibbonButton()
            button.Content = "My Button"
            button.Foreground = Brushes.White
            button.Background = New SolidColorBrush(ColorConverter.ConvertFromString("#2A579A"))
            button.VerticalContentAlignment = VerticalAlignment.Center

            Dim newGroup As RadRibbonGroup = New RadRibbonGroup()
            newGroup.Name = "new_group"
            newGroup.Header = "Group Name"
            newGroup.Items.Add(button)
            newGroup.SetValue(DiagramRibbonExtensions.RibbonTabHeaderProperty, "Home")

            Me.diagramRibbon.AdditionalGroups.Add(newGroup)
        End Sub
        ' << raddiagram-extensions-diagramribbon-diagramribbon-overview-example_5_add_radribbongroup_programmatically-vb
    End Class
End Namespace
