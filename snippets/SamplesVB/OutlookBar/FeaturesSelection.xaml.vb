Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.OutlookBar
    Public Partial Class FeaturesSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radoutlookbar-features-selection-block_2-vb
        Private Sub RadOutlookBar1_SelectionChanged(sender As Object, e As RoutedEventArgs)
            Dim newSelectedItem As RadOutlookBarItem = TryCast(TryCast(sender, RadOutlookBar).SelectedItem, RadOutlookBarItem)
        End Sub

        Private Sub RadOutlookBar1_PreviewSelectionChanged(sender As Object, e As RadSelectionChangedEventArgs)
            'use the Handled property to prevent the selection           
        End Sub
        ' << radoutlookbar-features-selection-block_2-vb

    End Class
End Namespace
