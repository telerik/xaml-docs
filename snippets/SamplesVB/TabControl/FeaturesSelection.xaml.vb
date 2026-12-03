Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.TabControl
    Public Partial Class FeaturesSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtabcontrol-features-selection-block_3-vb
        Private Sub radTabControl_PreviewSelectionChanged(sender As Object, e As RadSelectionChangedEventArgs)
            e.Handled = True
        End Sub
        ' << radtabcontrol-features-selection-block_3-vb

        ' >> radtabcontrol-features-selection-block_6-vb
        Private Sub radTabControl_SelectionChanged(sender As Object, e As RoutedEventArgs)
            Dim selectionArgs = CType(e, RadSelectionChangedEventArgs)
            Call MessageBox.Show("The selected tab item is " & CType(selectionArgs.AddedItems(0), RadTabItem).Header.ToString())
        End Sub
        ' << radtabcontrol-features-selection-block_6-vb

        Private Sub radTabControl_SelectionChanged(sender As Object, e As RadSelectionChangedEventArgs)

        End Sub

    End Class
End Namespace
