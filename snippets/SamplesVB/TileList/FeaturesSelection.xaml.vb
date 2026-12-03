Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.TileList
    Public Partial Class FeaturesSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtilelist-features-selection-block_3-vb
        Private Sub EmployeesTileList_SelectionChanged(sender As Object, e As SelectionChangedEventArgs)
            If e.RemovedItems.Count = 0 Then
                MessageBox.Show("Please choose an employee")
            End If
        End Sub
        ' << radtilelist-features-selection-block_3-vb

    End Class
End Namespace
