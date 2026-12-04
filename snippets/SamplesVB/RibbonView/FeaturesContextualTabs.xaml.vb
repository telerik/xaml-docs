Imports System.Windows

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class FeaturesContextualTabs
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radribbonview-features-contextual-tabs-block_13-vb
            Me.ribbonView.IsMouseWheelTabScrollingEnabled = False
            ' << radribbonview-features-contextual-tabs-block_13-vb
        End Sub

        ' >> radribbonview-features-contextual-tabs-block_10-vb
        Private Sub Group1Button_Click(sender As Object, e As RoutedEventArgs)
            If Not Me.ContextualGroup3.IsActive Then Me.ContextualGroup3.IsActive = True
            If Me.ContextualGroup4.IsActive Then Me.ContextualGroup4.IsActive = False
        End Sub
        Private Sub Group2Button_Click(sender As Object, e As RoutedEventArgs)
            If Not Me.ContextualGroup4.IsActive Then Me.ContextualGroup4.IsActive = True
            If Me.ContextualGroup3.IsActive Then Me.ContextualGroup3.IsActive = False
        End Sub
        ' << radribbonview-features-contextual-tabs-block_10-vb
    End Class
End Namespace
