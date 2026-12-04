Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesInlineEditing
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private scheduleView As RadScheduleView = New RadScheduleView()

        Private Sub ConfigureInlineEditing()
            ' >> radscheduleview-features-inline-editing-block_2-vb
            scheduleView.IsInlineEditingEnabled = False
            ' << radscheduleview-features-inline-editing-block_2-vb
        End Sub

    End Class
End Namespace
