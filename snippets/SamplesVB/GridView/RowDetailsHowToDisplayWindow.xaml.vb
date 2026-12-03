Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.ComponentModel
Imports System.Windows.Media
Imports Telerik.Windows.Controls.GridView
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class RowDetailsHowToDisplayWindow
        Inherits Window
        Private window As RadWindow
        Private clubsGrid As RadGridView
        Private gridView As RadGridView
        Private LayoutRoot As Grid

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-row-details-how-to-display-window-example_1_creating_a_radwindow_and_setting_a_detailspresenter_as_its_content-vb
        Private Sub Grid_Loaded(sender As Object, e As RoutedEventArgs)
            window = New RadWindow()
    ' Link the external details presenter to our RadGridView.
            window.Content = New DetailsPresenter() With {
    .DetailsProvider = clubsGrid.RowDetailsProvider
}
            window.WindowStartupLocation = WindowStartupLocation.Manual
            window.Header = "Row Details"
            window.ResizeMode = ResizeMode.NoResize
            AddHandler gridView.RowDetailsProvider.PropertyChanged, AddressOf OnRowDetailsProviderPropertyChanged
        End Sub
        ' << radgridview-row-details-how-to-display-window-example_1_creating_a_radwindow_and_setting_a_detailspresenter_as_its_content-vb

        ' >> radgridview-row-details-how-to-display-window-example_2_the_idetailsprovider_interface-vb
        Public Interface IDetailsProvider
            Inherits INotifyPropertyChanged
            ReadOnly Property Template As DataTemplate
            ReadOnly Property Visibility As Visibility
            ReadOnly Property DataContext As Object
            'Rest of the code is omitted
        End Interface
        ' << radgridview-row-details-how-to-display-window-example_2_the_idetailsprovider_interface-vb

        ' >> radgridview-row-details-how-to-display-window-example_3_handling_the_propertychanged_event-vb
        Private Sub OnRowDetailsProviderPropertyChanged(sender As Object, e As PropertyChangedEventArgs)
            If Equals(e.PropertyName, "DataContext") Then
                ' This indicates that selection has changed in RadGridView.
                Dim currentItem = clubsGrid.RowDetailsProvider.DataContext
                If currentItem IsNot Nothing Then
                    ' A row is selected.
                    Dim row = TryCast(gridView.ItemContainerGenerator.ContainerFromItem(currentItem), GridViewRow)
                    Dim newLocation = CalculateWindowLocation(row)
                    ' Show the window next to the row on the right
                    window.Left = newLocation.X
                    window.Top = newLocation.Y
                    window.Show()
                Else
                    ' There is no selection.
                    window.Close()
                End If
            End If
        End Sub

        Private Function CalculateWindowLocation(row As GridViewRow) As Point
            Dim lastCell = row.Cells(row.Cells.Count - 1)
            Dim generalTransform = lastCell.TransformToVisual(LayoutRoot)
            Return generalTransform.Transform(New Point(lastCell.ActualWidth + 10, 0))
        End Function
        ' << radgridview-row-details-how-to-display-window-example_3_handling_the_propertychanged_event-vb
    End Class
End Namespace
