Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class FeaturesSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radribbonview-features-selection-block_3-vb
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
        Private Sub radRibbonView_SelectionChanged(sender As Object, e As RadSelectionChangedEventArgs)
            ' Get the ribbonView
            Dim ribbonView As RadRibbonView = TryCast(sender, RadRibbonView)
            'Get the selected items
            Dim selectedItems = e.AddedItems
            'Get the unselected items
            Dim unselectedItems = e.RemovedItems
        End Sub
        ' << radribbonview-features-selection-block_3-vb

    End Class
End Namespace
