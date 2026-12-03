Imports System.Windows

Namespace WpfApplication.SamplesCS.Buttons
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radbuttons-getting-started-example_2_defining_a_click_event_handler-vb
        Private Sub radButton_Click(sender As Object, e As RoutedEventArgs)
            'implement your logic here.
        End Sub
        ' << radbuttons-getting-started-example_2_defining_a_click_event_handler-vb

        ' >> radbuttons-getting-started-example_2_defining_a_click_event_handler-vb
        Private Sub pathButton_Click(sender As Object, e As RoutedEventArgs)
            'implement your logic here.
        End Sub
        ' << radbuttons-getting-started-example_2_defining_a_click_event_handler-vb
    End Class
End Namespace
