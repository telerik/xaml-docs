Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.LayoutControl

Namespace WpfApplication.SamplesCS.LayoutControl
    Public Partial Class FeaturesToolboxLayoutcontroltoolbox
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private layoutControlToolBox As LayoutControlToolBox = New LayoutControlToolBox()

        Public Sub SetupToolboxInCode()
            ' >> radlayoutcontrol-features-toolbox-layoutcontroltoolbox-example_2_setting_up_the_toolbox_in_code-vb
            Dim layoutControl As RadLayoutControl = New RadLayoutControl()
            Dim toolbox = New LayoutControlToolBox()
            toolbox.LayoutControl = layoutControl
            layoutControl.AdditionalCanvasItems.Add(toolbox)
            ' << radlayoutcontrol-features-toolbox-layoutcontroltoolbox-example_2_setting_up_the_toolbox_in_code-vb
        End Sub

        Public Sub SetIsOpen()
            ' >> radlayoutcontrol-features-toolbox-layoutcontroltoolbox-example_4_setting_the_isopen_property_in_code-vb
            layoutControlToolBox.IsOpen = True
            ' << radlayoutcontrol-features-toolbox-layoutcontroltoolbox-example_4_setting_the_isopen_property_in_code-vb
        End Sub
    End Class
End Namespace
