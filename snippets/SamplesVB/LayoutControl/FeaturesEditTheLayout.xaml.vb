Imports System.Windows

Namespace WpfApplication.SamplesCS.LayoutControl
    Public Partial Class FeaturesEditTheLayout
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Sub SetIsInEditMode()
            ' >> radlayoutcontrol-features-edit-the-layout-example_2_setting_isineditmode_in_code-vb
            Me.layoutControl.IsInEditMode = True
            ' << radlayoutcontrol-features-edit-the-layout-example_2_setting_isineditmode_in_code-vb
        End Sub
    End Class
End Namespace
