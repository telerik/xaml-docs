Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class FeaturesRibbonControlsRibbonTab
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radribbonview-features-ribbon-controls-ribbon-tab-block_4-vb
            Dim currentlySelectedTab As RadRibbonTab = Me.radRibbonView.SelectedTab
            ' << radribbonview-features-ribbon-controls-ribbon-tab-block_4-vb
        End Sub



        ' >> radribbonview-features-ribbon-controls-ribbon-tab-block_7-vb
        Private Sub radRibbonView_PreviewSelectionChanged(sender As Object, e As RadSelectionChangedEventArgs)
            ' Get the ribbonView
            Dim ribbonView As RadRibbonView = TryCast(sender, RadRibbonView)
            'Get the selected items
            Dim selectedItems = e.AddedItems
            'Get the unselected items
            Dim unselectedItems = e.RemovedItems
            ' Cancel the selection
            e.Handled = True
        End Sub
        ' << radribbonview-features-ribbon-controls-ribbon-tab-block_7-vb

        ' >> radribbonview-features-ribbon-controls-ribbon-tab-block_10-vb
        Private Sub radRibbonView_SelectionChanged(sender As Object, e As RadSelectionChangedEventArgs)
            ' Get the ribbonView
            Dim ribbonView As RadRibbonView = TryCast(sender, RadRibbonView)
            'Get the selected items
            Dim selectedItems = e.AddedItems
            'Get the unselected items
            Dim unselectedItems = e.RemovedItems
        End Sub
        ' << radribbonview-features-ribbon-controls-ribbon-tab-block_10-vb

    End Class
End Namespace
