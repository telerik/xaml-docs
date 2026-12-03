Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Linq

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class FeaturesSaveLoadLayoutCustomSaveLoadLayout
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddocking-features-save-load-layout-custom-save-load-layout-example_2_adding_properties_to_elementproperties-vb
        Private Sub radDocking_ElementLayoutSaving(sender As Object, e As LayoutSerializationSavingEventArgs)
            Dim pane = TryCast(e.AffectedElement, RadPane)

            If e.AffectedElementSerializationTag.Equals("PaneTop1") AndAlso pane IsNot Nothing Then
                e.ElementProperties.Add("CanFloat", pane.CanFloat.ToString())
            End If
        End Sub
        ' << raddocking-features-save-load-layout-custom-save-load-layout-example_2_adding_properties_to_elementproperties-vb
        Friend Class WrapperClass4
            ' >> raddocking-features-save-load-layout-custom-save-load-layout-example_3_prevent_properties_from_saving-vb
            Private Sub radDocking_ElementLayoutSaving(sender As Object, e As LayoutSerializationSavingEventArgs)
                Dim pane = TryCast(e.AffectedElement, RadPane)

                If e.AffectedElementSerializationTag.Equals("PaneTop1") AndAlso pane IsNot Nothing Then
                    e.ElementProperties.Add("CanFloat", pane.CanFloat.ToString())
                    If e.ElementProperties.ContainsKey("Header") Then
                        e.ElementProperties.Remove("Header")
                    End If
                End If
            End Sub
            ' << raddocking-features-save-load-layout-custom-save-load-layout-example_3_prevent_properties_from_saving-vb
        End Class

        Friend Class Wrapper2
            ' >> raddocking-features-save-load-layout-custom-save-load-layout-example_5_exclude_from_saving-vb
            Private Sub radDocking_ElementLayoutSaving(sender As Object, e As LayoutSerializationSavingEventArgs)
                If e.AffectedElementSerializationTag.Equals("PaneGroup") OrElse e.AffectedElementSerializationTag.Equals("DocumentPane") Then
                    e.Cancel = True
                End If
            End Sub
            ' << raddocking-features-save-load-layout-custom-save-load-layout-example_5_exclude_from_saving-vb
        End Class



        ' >> raddocking-features-save-load-layout-custom-save-load-layout-example_7_restore_value_of_saved_property-vb
        Private Sub radDocking_ElementLoading(sender As Object, e As LayoutSerializationLoadingEventArgs)
            Dim pane = TryCast(e.AffectedElement, RadPane)

            If e.AffectedElementSerializationTag.Equals("PaneTop1") AndAlso pane IsNot Nothing Then
                Dim canFloat = Enumerable.First(Of KeyValuePair(Of Global.System.[String], Global.System.[String]))(e.ElementProperties, CType(Function(p) CBool(Equals(p.Key, "CanFloat")), Func(Of KeyValuePair(Of String, String), Boolean))).Value.ToString()
                pane.CanFloat = Boolean.Parse(canFloat)
            End If
        End Sub
        ' << raddocking-features-save-load-layout-custom-save-load-layout-example_7_restore_value_of_saved_property-vb
        Friend Class WrapperClass
            ' >> raddocking-features-save-load-layout-custom-save-load-layout-example_8_exclude_properties_from_loading-vb
            Private Sub radDocking_ElementLoading(sender As Object, e As LayoutSerializationLoadingEventArgs)
                If e.AffectedElementSerializationTag.Contains("PaneLeft") Then
                    If e.ElementProperties.ContainsKey("Header") Then
                        e.ElementProperties.Remove("Header")
                    End If
                End If
            End Sub
            ' << raddocking-features-save-load-layout-custom-save-load-layout-example_8_exclude_properties_from_loading-vb
        End Class



        ' >> raddocking-features-save-load-layout-custom-save-load-layout-example_9_custom_loading_of_elements-vb
        Private Sub radDocking_CustomElementLoading(sender As Object, e As LayoutSerializationCustomLoadingEventArgs)
            If Equals(e.CustomElementTypeName, "MyRadPane") Then
                e.SetAffectedElement(New MyRadPane())
            End If
        End Sub
        ' << raddocking-features-save-load-layout-custom-save-load-layout-example_9_custom_loading_of_elements-vb
        Friend Class MyRadPane
            Inherits RadPane

        End Class
        ' >> raddocking-features-save-load-layout-custom-save-load-layout-example_10_prevent_element_from_cleaning-vb
        Private Sub radDocking_ElementLayoutCleaning(sender As Object, e As LayoutSerializationCleaningEventArgs)
            If e.AffectedElementSerializationTag.Contains("PaneLeft") Then
                e.Cancel = True
            End If
        End Sub
        ' << raddocking-features-save-load-layout-custom-save-load-layout-example_10_prevent_element_from_cleaning-vb
    End Class
End Namespace
