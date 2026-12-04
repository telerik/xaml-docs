Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.GridView
Imports System.Collections
Imports System

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class RowDetailsHowToFindControlRowDetails
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-row-details-how-to-find-control-row-details-block_3-vb
        Private Sub gridView_LoadingRowDetails(sender As Object, e As GridViewRowDetailsEventArgs)
            Dim countries As RadComboBox = TryCast(e.DetailsElement.FindName("rcbCountries"), RadComboBox)
            countries.ItemsSource = GetCountries()
        End Sub
        ' << radgridview-row-details-how-to-find-control-row-details-block_3-vb

        Private Function GetCountries() As IEnumerable
            Throw New NotImplementedException()
        End Function
    End Class
End Namespace
