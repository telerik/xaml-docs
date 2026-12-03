Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports Telerik.Windows.Controls.LayoutControl

Namespace WpfApplication.SamplesCS.LayoutControl
    Public Partial Class FeaturesSaveLoadLayout
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Sub SaveAndLoadLayout()
            ' >> radlayoutcontrol-features-save-load-layout-example_2_saving_the_layout-vb
            Dim serializationString As String = Me.layoutControl.SaveToXmlString()
            ' << radlayoutcontrol-features-save-load-layout-example_2_saving_the_layout-vb

            ' >> radlayoutcontrol-features-save-load-layout-example_4_loading_the_layout-vb
            Me.layoutControl.LoadFromXmlString(serializationString)
            ' << radlayoutcontrol-features-save-load-layout-example_4_loading_the_layout-vb
        End Sub

        ' >> radlayoutcontrol-features-save-load-layout-example_3_setting_serializationid_in_code-vb
        Private Sub layoutControl_ElementSaving(sender As Object, e As Serialization.LayoutElementSavingEventArgs)
            Dim serializationId = RadLayoutControl.GetSerializationId(e.Element)
            If String.IsNullOrEmpty(serializationId) Then
                serializationId = Guid.NewGuid().ToString()
                RadLayoutControl.SetSerializationId(e.Element, serializationId)
            End If
        End Sub
        ' << radlayoutcontrol-features-save-load-layout-example_3_setting_serializationid_in_code-vb

        ' >> radlayoutcontrol-features-save-load-layout-example_5_create_new_instance_of_the_removed_element-vb
        Private Sub LayoutControl_ElementLoading(sender As Object, e As Serialization.LayoutElementLoadingEventArgs)
            If e.Element Is Nothing Then
                e.Element = CreateElementByType(e.Info("Type"))
            End If
        End Sub

        Private Function CreateElementByType(type As Object) As FrameworkElement
            If type.Equals("Telerik.Windows.Controls.LayoutControlGroup") Then
                Return New LayoutControlGroup()
            ElseIf type.Equals("Telerik.Windows.Controls.LayoutControlExpanderGroup") Then
                Return New LayoutControlExpanderGroup()
            ElseIf type.Equals("Telerik.Windows.Controls.LayoutControlTabGroup") Then
                Return New LayoutControlTabGroup()
            ElseIf type.Equals("Telerik.Windows.Controls.LayoutControl.LayoutControlSplitter") Then
                Return New LayoutControlSplitter()
            End If
            Return Nothing
        End Function
        ' << radlayoutcontrol-features-save-load-layout-example_5_create_new_instance_of_the_removed_element-vb

        Public Class Example6Handlers
            ' >> radlayoutcontrol-features-save-load-layout-example_6_saving_custom_property-vb
            Private Sub layoutControl_ElementSaving(sender As Object, e As Serialization.LayoutElementSavingEventArgs)
                ' save a custom property
                e.Info("Opacity") = e.Element.Opacity
            End Sub

            Private Sub layoutControl_ElementLoading(sender As Object, e As Serialization.LayoutElementLoadingEventArgs)
                ' load and set the property
                Dim opacity = e.Info("Opacity")
                e.Element.Opacity = Double.Parse(opacity.ToString())
            End Sub
            ' << radlayoutcontrol-features-save-load-layout-example_6_saving_custom_property-vb
        End Class

        ' >> radlayoutcontrol-features-save-load-layout-example_7_replacing_the_value_of_a_saved_property-vb
        Private Sub layoutControl_ElementSaved(sender As Object, e As Serialization.LayoutElementSerializationEventArgs)
            ' replace the value of the VerticalAlignment property saved in the SerializationInfo object
            e.Info("VerticalAlignment") = VerticalAlignment.Top
        End Sub
        ' << radlayoutcontrol-features-save-load-layout-example_7_replacing_the_value_of_a_saved_property-vb

        ' >> radlayoutcontrol-features-save-load-layout-example_8_cancel_loading-vb
        Private Sub layoutControl_ElementLoadingMethod(sender As Object, e As Serialization.LayoutElementLoadingEventArgs)
            e.Cancel = True
        End Sub
        ' << radlayoutcontrol-features-save-load-layout-example_8_cancel_loading-vb

        Public Class Example9Handlers
            ' >> radlayoutcontrol-features-save-load-layout-example_9_cancel_saving-vb
            Private Sub layoutControl_ElementSaving(sender As Object, e As Serialization.LayoutElementSavingEventArgs)
                e.Cancel = True
            End Sub
            ' << radlayoutcontrol-features-save-load-layout-example_9_cancel_saving-vb
        End Class


    End Class
End Namespace
