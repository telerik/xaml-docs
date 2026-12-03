Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Animation
Imports System.Windows

Namespace WpfApplication.SamplesCS.FileDialogs
    Public Partial Class HowToImproveLoadPerformance
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private fileDialog As DialogWindowBase

        Private Sub Example1Method()
            ' >> radfiledialogs-how-to-improve-load-performance-example_1_disable_animations_in_the_file_dialogs-vb
            AnimationManager.SetIsAnimationEnabled(fileDialog, False)
            ' << radfiledialogs-how-to-improve-load-performance-example_1_disable_animations_in_the_file_dialogs-vb
        End Sub
    End Class
End Namespace
