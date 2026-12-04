Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.NavigationView
    Public Partial Class FeaturesHierarchy
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radnavigationview-features-hierarchy-block_8-vb
        Private Sub RadNavigationView_ItemExpanded(sender As Object, e As RoutedEventArgs)
            Dim expandedItem = CType(e.OriginalSource, RadNavigationViewItem)
        End Sub
        ' << radnavigationview-features-hierarchy-block_8-vb

    End Class
End Namespace
