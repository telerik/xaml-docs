Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls.Diagrams
Imports Telerik.Windows.Controls.Diagrams.Extensions
Imports Telerik.Windows.Diagrams.Core

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoHowtoSerializeViewport
        Inherits Window

        Public Sub New()
            Me.InitializeComponent()
        End Sub


        Public Partial Class MainWindow
            Inherits Window
            Private radDiagram As RadDiagram
            ' >> raddiagram-howto-howto-serialize-viewport-example_2_code_behind_logic-vb
            Private fileManager As FileManager
            Private Shared savedZoomFactor As Double
            Private Shared savedDiagramPosition As Point

            Shared Sub New()
                Dim saveBinding = New CommandBinding(DiagramCommands.Save, AddressOf ExecuteSave, AddressOf CanExecutedSave)
                Dim openBinding = New CommandBinding(DiagramCommands.Open, AddressOf ExecuteOpen)

                CommandManager.RegisterClassCommandBinding(GetType(MainWindow), saveBinding)
                CommandManager.RegisterClassCommandBinding(GetType(MainWindow), openBinding)
            End Sub

            Public Sub New()
                fileManager = New FileManager(radDiagram)
                AddHandler radDiagram.MetadataSerialized, AddressOf Diagram_MetadataSerialized
                AddHandler radDiagram.MetadataDeserialized, AddressOf Diagram_MetadataDeserialized
            End Sub

            Private Sub Diagram_MetadataDeserialized(sender As Object, e As DiagramSerializationRoutedEventArgs)
                Dim topLeft = e.SerializationInfo("viewPortTopLeft")
                If topLeft IsNot Nothing Then
                    savedDiagramPosition = Utils.ToPoint(CStr(topLeft)).Value
                    savedZoomFactor = Double.Parse(CStr(e.SerializationInfo("Zoom")))
                End If
            End Sub

            Private Sub Diagram_MetadataSerialized(sender As Object, e As DiagramSerializationRoutedEventArgs)
                e.SerializationInfo("viewPortTopLeft") = radDiagram.Viewport.TopLeft.ToInvariant()
            End Sub

            Private Shared Sub ExecuteOpen(sender As Object, e As ExecutedRoutedEventArgs)
                Dim owner = TryCast(sender, MainWindow)
                If owner IsNot Nothing Then
                    owner.radDiagram.Clear()
                    owner.fileManager.LoadFromFile()

                    owner.radDiagram.BringIntoView(savedDiagramPosition, savedZoomFactor)
                End If
            End Sub

            Private Shared Sub CanExecutedSave(sender As Object, e As CanExecuteRoutedEventArgs)
                Dim owner = TryCast(sender, MainWindow)
                e.CanExecute = owner IsNot Nothing AndAlso owner.radDiagram IsNot Nothing AndAlso owner.radDiagram.Items.Count > 0
            End Sub

            Private Shared Sub ExecuteSave(sender As Object, e As ExecutedRoutedEventArgs)
                Dim owner = TryCast(sender, MainWindow)
                If owner IsNot Nothing Then owner.fileManager.SaveToFile()
            End Sub
            ' << raddiagram-howto-howto-serialize-viewport-example_2_code_behind_logic-vb
        End Class

    End Class
End Namespace
