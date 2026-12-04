Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Linq

Namespace WpfApplication.SamplesCS.TabControl
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtabcontrol-events-block_2-vb
        Private Sub TabControl_PreviewTabClosed(sender As Object, e As PreviewTabChangedEventArgs)
            If Equals(e.TabItem.Header.ToString(), "Tab 1") Then
                e.Cancel = True
            End If
        End Sub
        ' << radtabcontrol-events-block_2-vb

        ' >> radtabcontrol-events-block_4-vb
        Private Sub RadTabControl_PreviewTabUnpinned(sender As Object, e As PreviewTabChangedEventArgs)
            MessageBox.Show($"{e.TabItem.Header} is about to be unpinned.")
        End Sub
        ' << radtabcontrol-events-block_4-vb

        ' >> radtabcontrol-events-block_6-vb
        Private Sub RadTabControl_PreviewTabPinned(sender As Object, e As PreviewTabChangedEventArgs)
            e.Cancel = True
        End Sub
        ' << radtabcontrol-events-block_6-vb

        ' >> radtabcontrol-events-block_8-vb
        Private Sub RadTabControl_DropDownOpened(sender As Object, e As DropDownEventArgs)
            Dim dropDownItems As List(Of String) = e.DropDownItemsSource.Cast(Of String)().ToList()
            dropDownItems.Add("New DropDown Item.")
            e.DropDownItemsSource = dropDownItems
        End Sub
        ' << radtabcontrol-events-block_8-vb

    End Class
End Namespace
