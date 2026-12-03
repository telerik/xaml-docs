Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.LayoutControl

Namespace WpfApplication.SamplesCS.LayoutControl
    Public Partial Class FeaturesLayoutSplitter
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private layoutControl As RadLayoutControl = New RadLayoutControl()

        Public Sub AddSplitter()
            ' >> radlayoutcontrol-features-layout-splitter-example_2_defining_the_splitter_in_code-vb
            Dim splitter As LayoutControlSplitter = New LayoutControlSplitter()
            layoutControl.Items.Add(splitter)
            ' << radlayoutcontrol-features-layout-splitter-example_2_defining_the_splitter_in_code-vb
        End Sub
    End Class
End Namespace
