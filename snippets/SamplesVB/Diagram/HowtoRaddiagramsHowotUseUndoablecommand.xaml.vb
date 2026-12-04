Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Diagrams.Core

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoRaddiagramsHowotUseUndoablecommand
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radDiagram As RadDiagram

        Private Sub ExecuteUndoableCommand()
            ' >> raddiagram-howto-raddiagrams-howot-use-undoablecommand-example_1_executing_command-vb
            Dim service As UndoRedoService = TryCast(radDiagram.ServiceLocator.GetService(Of IUndoRedoService)(), UndoRedoService)
            Dim undoableCommand As UndoableDelegateCommand = New UndoableDelegateCommand("MyUndoableCommand", Sub(o)
                                                                                                                  ' set the new status
                                                                                                              End Sub, Sub(o)
                                                                                                                           ' set the previous status
                                                                                                                       End Sub)
            service.ExecuteCommand(undoableCommand)
            ' << raddiagram-howto-raddiagrams-howot-use-undoablecommand-example_1_executing_command-vb
        End Sub

        ' >> raddiagram-howto-raddiagrams-howot-use-undoablecommand-example_3_setting_a_property_of_raddiagramshape_using_a_command-vb
        Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
            Dim service As UndoRedoService = TryCast(Me.diagram.ServiceLocator.GetService(Of IUndoRedoService)(), UndoRedoService)
            Dim undoableCommand As UndoableDelegateCommand = New UndoableDelegateCommand("ChangeRotatonAngleCommand", Sub(o) Me.shape.RotationAngle += 45, Sub(o) Me.shape.RotationAngle -= 45)
            service.ExecuteCommand(undoableCommand)
        End Sub
        ' << raddiagram-howto-raddiagrams-howot-use-undoablecommand-example_3_setting_a_property_of_raddiagramshape_using_a_command-vb
    End Class
End Namespace
