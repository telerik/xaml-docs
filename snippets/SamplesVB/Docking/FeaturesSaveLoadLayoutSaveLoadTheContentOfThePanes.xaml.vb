Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class FeaturesSaveLoadLayoutSaveLoadTheContentOfThePanes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Function GetPaneContent(serializationTag As String) As Object
            Return Nothing
        End Function

        ' >> raddocking-features-save-load-layout-save-load-the-content-of-the-panes-example_1_setting_serializationtag-vb
        Private Sub radDocking_PaneGroupCreated(sender As Object, e As Telerik.Windows.Controls.Docking.ElementCreatedEventArgs)
            Dim newGroup = TryCast(e.CreatedElement, RadPaneGroup)

            If newGroup IsNot Nothing AndAlso Equals(RadDocking.GetSerializationTag(newGroup), Nothing) Then
                RadDocking.SetSerializationTag(newGroup, "CustomSerializationTag")
            End If
        End Sub
        ' << raddocking-features-save-load-layout-save-load-the-content-of-the-panes-example_1_setting_serializationtag-vb

        ' >> raddocking-features-save-load-layout-save-load-the-content-of-the-panes-example_4_get_content_of_pane-vb
        Private Sub radDocking_ElementLoaded(sender As Object, e As LayoutSerializationEventArgs)
            Dim pane = TryCast(e.AffectedElement, RadPane)
            If pane IsNot Nothing Then
                pane.Content = GetPaneContent(e.AffectedElementSerializationTag)
            End If
        End Sub
        ' << raddocking-features-save-load-layout-save-load-the-content-of-the-panes-example_4_get_content_of_pane-vb
    End Class
End Namespace
