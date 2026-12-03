Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class FeaturesPanesRadpane
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub AddRadPanesToRadDocking()
            ' >> raddocking-features-panes-radpane-example_1_add_radpanes_to_raddocking-vb
            Dim radPane1 As RadPane = New RadPane()
            radPane1.Header = "Document 1"
            radPane1.Content = New TextBlock() With {
                .Text = "Some simple text here"
            }

            Dim radPane2 As RadPane = New RadPane()
            radPane2.Header = "Document 2"
            radPane2.Content = New TextBlock() With {
                .Text = "Some simple text here"
            }

            Dim radPaneGroup = New RadPaneGroup()
            radPaneGroup.Items.Add(radPane1)
            radPaneGroup.Items.Add(radPane2)
            Dim radSplitContainer = New RadSplitContainer()
            radSplitContainer.Items.Add(radPaneGroup)
            Me.radDocking.Items.Add(radSplitContainer)
            ' << raddocking-features-panes-radpane-example_1_add_radpanes_to_raddocking-vb
        End Sub
    End Class
End Namespace
