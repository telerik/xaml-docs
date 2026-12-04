Imports System.Windows
Imports Telerik.Windows.Controls.Data.PropertyGrid

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class FeaturesEditModes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpropertygrid-features-edit-modes-block_4-vb
        Private Sub RpgBeginningEdit(sender As Object, e As PropertyGridBeginningEditEventArgs)
            ' Custom logic
            e.Cancel = True
        End Sub
        ' << radpropertygrid-features-edit-modes-block_4-vb

    End Class
End Namespace
