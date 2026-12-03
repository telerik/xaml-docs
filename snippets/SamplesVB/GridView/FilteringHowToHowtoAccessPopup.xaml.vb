Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Controls.Primitives
Imports Telerik.Windows.Controls.GridView
Imports System.Linq

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringHowToHowtoAccessPopup
        Inherits Window
        Private myGrid As RadGridView
        Private clubsGrid As RadGridView

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-filtering-how-to-howto-access-popup-block_1-vb
        Private Sub grid_Loaded_1(sender As Object, e As RoutedEventArgs)
            Dispatcher.BeginInvoke(New Action(Sub() FindPopups()))
        End Sub

        Private Sub FindPopups()
            For Each headerCell In myGrid.ChildrenOfType(Of GridViewHeaderCell)()
                Dim popUp = headerCell.ChildrenOfType(Of Popup)().FirstOrDefault()

                ' do any modification on the Popup itself
            Next
        End Sub
        ' << radgridview-filtering-how-to-howto-access-popup-block_1-vb

        ' >> radgridview-filtering-how-to-howto-access-popup-block_2-vb
        Private Sub Button1_Click(sender As Object, e As RoutedEventArgs)
            Enumerable.First(clubsGrid.ChildrenOfType(Of FilteringDropDown)).IsDropDownOpen = True
        End Sub
        ' << radgridview-filtering-how-to-howto-access-popup-block_2-vb
    End Class
End Namespace
