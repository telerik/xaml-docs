Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls.TimeBar

Namespace WpfApplication.SamplesCS.TimeBar
    Public Partial Class FeaturesCommands
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private radTimeBar As RadTimeBar

        ' >> radtimebar-features-commands-block_2-vb
        Private Sub RadButton_Click(sender As Object, e As RoutedEventArgs)
            Dim centerSelection As RoutedUICommand = TryCast(RadTimeBarCommands.CenterSelection, RoutedUICommand)
            centerSelection.Execute(Nothing, radTimeBar)
        End Sub
        ' << radtimebar-features-commands-block_2-vb

    End Class
End Namespace
