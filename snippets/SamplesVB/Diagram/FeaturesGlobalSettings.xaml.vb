Imports System.Windows
Imports Telerik.Windows.Diagrams.Core

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class FeaturesGlobalSettings
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-features-global-settings-example_1_setting_diagram_constants-vb
            DiagramConstants.MinimumZoom = 0.5
            DiagramConstants.MaximumZoom = 4
            DiagramConstants.StartDragDelta = 10
            ' << raddiagram-features-global-settings-example_1_setting_diagram_constants-vb
        End Sub


    End Class
End Namespace
