Imports System.Windows

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class FeaturesBringIntoViewAutoFitSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-features-bring-into-view-auto-fit-support-block_2-vb
            Me.diagram.BringIntoView(New Rect(220, 180, 300, 100))
            ' << raddiagram-features-bring-into-view-auto-fit-support-block_2-vb

            ' >> raddiagram-features-bring-into-view-auto-fit-support-block_3-vb
            Me.diagram.BringIntoView(Me.diagramShape)
            ' << raddiagram-features-bring-into-view-auto-fit-support-block_3-vb

            ' >> raddiagram-features-bring-into-view-auto-fit-support-block_4-vb
            Me.diagram.BringIntoView(New Point(200, 160))
            ' << raddiagram-features-bring-into-view-auto-fit-support-block_4-vb

            ' >> raddiagram-features-bring-into-view-auto-fit-support-block_5-vb
            Me.diagram.AutoFit()
            ' << raddiagram-features-bring-into-view-auto-fit-support-block_5-vb

            ' >> raddiagram-features-bring-into-view-auto-fit-support-block_6-vb
            Me.diagram.AutoFit(New Thickness(100))
            ' << raddiagram-features-bring-into-view-auto-fit-support-block_6-vb
        End Sub


    End Class
End Namespace
