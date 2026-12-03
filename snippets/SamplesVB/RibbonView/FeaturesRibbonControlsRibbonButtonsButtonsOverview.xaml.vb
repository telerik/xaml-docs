Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input
Imports System.Windows.Media
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class FeaturesRibbonControlsRibbonButtonsButtonsOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radribbonview-features-ribbon-controls-ribbon-buttons-buttons-overview-block_4-vb
        Private Sub RadRibbonButton_Click(sender As Object, e As RoutedEventArgs)
            'place your custom logic here.
        End Sub
        ' << radribbonview-features-ribbon-controls-ribbon-buttons-buttons-overview-block_4-vb
    End Class

    ' >> radribbonview-features-ribbon-controls-ribbon-buttons-buttons-overview-block_6-vb
    Public Partial Class RibbonButtonsSample
        Inherits UserControl
        Public Shared ReadOnly EquationCommand As RoutedUICommand = New RoutedUICommand("Equation", "EquationCommand", GetType(RibbonButtonsSample))
        Public Sub New()
            Call CommandManager.AddExecutedHandler(Me, New ExecutedRoutedEventHandler(AddressOf OnExecuted))
            Call CommandManager.AddCanExecuteHandler(Me, New CanExecuteRoutedEventHandler(AddressOf OnCanExecute))
        End Sub
        Private Sub OnExecuted(sender As Object, e As ExecutedRoutedEventArgs)
            Dim LayoutRoot = TryCast(sender, RadRibbonButton).ParentOfType(Of Grid)()
            LayoutRoot.Background = New SolidColorBrush(Colors.Blue)
        End Sub
        Private Sub OnCanExecute(sender As Object, e As CanExecuteRoutedEventArgs)
            e.CanExecute = True
        End Sub
    End Class
    ' << radribbonview-features-ribbon-controls-ribbon-buttons-buttons-overview-block_6-vb

End Namespace
