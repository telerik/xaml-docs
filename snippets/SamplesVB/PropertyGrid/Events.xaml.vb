Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpropertygrid-events-block_1-vb
        Private Sub PropertyGrid_Filtering(sender As Object, e As Telerik.Windows.Controls.Data.PropertyGrid.PropertyGridFilteringEventArgs)
            e.Cancel = True
        End Sub
        ' << radpropertygrid-events-block_1-vb

        ' >> radpropertygrid-events-block_2-vb
        Private Sub PropertyGrid_BeginningEdit(sender As Object, e As Telerik.Windows.Controls.Data.PropertyGrid.PropertyGridBeginningEditEventArgs)
            e.Field.Content = "Test"
        End Sub
        ' << radpropertygrid-events-block_2-vb

        ' >> radpropertygrid-events-block_3-vb
        Private Sub PropertyGrid_EditEnded(sender As Object, e As Telerik.Windows.Controls.Data.PropertyGrid.PropertyGridEditEndedEventArgs)
            If e.EditAction = Data.PropertyGrid.PropertyGridEditEndedAction.Commit Then
                ' submit changes to database
            End If
        End Sub
        ' << radpropertygrid-events-block_3-vb

        ' >> radpropertygrid-events-block_4-vb
        Private Sub RadPropertyGrid_PropertySetValueChanged(sender As Object, e As Telerik.Windows.Controls.Data.PropertyGrid.PropertySetValueChangedEventArgs)
            Dim items = e.Items
            Dim name = e.PropertyName
            Dim newValue = e.Value
        End Sub
        ' << radpropertygrid-events-block_4-vb

    End Class
End Namespace
