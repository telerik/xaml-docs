Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class FeaturesCheckBoxSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-features-check-box-support-block_4-vb
        Private Sub EnableCheckBoxes()
            Me.radTreeView.IsOptionElementsEnabled = True
        End Sub
        ' << radtreeview-features-check-box-support-block_4-vb

        Private Sub SetTriStateMode()
            ' >> radtreeview-features-check-box-support-block_7-vb
            Me.radTreeView.IsTriStateMode = True
            ' << radtreeview-features-check-box-support-block_7-vb
        End Sub

        ' >> radtreeview-features-check-box-support-block_8-vb
        Private Sub RadTreeViewItem_Checked(sender As Object, e As RadRoutedEventArgs)
            Dim isInitiallyChecked As Boolean = TryCast(e, RadTreeViewCheckEventArgs).IsUserInitiated
        End Sub
        ' << radtreeview-features-check-box-support-block_8-vb

        ' >> radtreeview-features-check-box-support-block_11-vb
        Private Sub radTreeView_Checked(sender As Object, e As RadRoutedEventArgs)
            TryCast(e.Source, RadTreeViewItem).Foreground = New SolidColorBrush(Colors.Green)
        End Sub
        ' << radtreeview-features-check-box-support-block_11-vb


        Private Sub radTreeView_PreviewChecked(sender As Object, e As RadRoutedEventArgs)

        End Sub

        Private Sub radTreeView_PreviewUnchecked(sender As Object, e As RadRoutedEventArgs)

        End Sub

        Private Sub radTreeView_Unchecked(sender As Object, e As RadRoutedEventArgs)

        End Sub
    End Class
End Namespace
