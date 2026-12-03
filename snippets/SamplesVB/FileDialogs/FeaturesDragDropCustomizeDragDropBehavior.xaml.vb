Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.FileDialogs.DragDrop
Imports DragDropState = Telerik.Windows.Controls.FileDialogs.DragDrop.DragDropState
Imports System.IO
Imports System.Linq
Imports System.Windows

Namespace WpfApplication.SamplesCS.FileDialogs
    Public Partial Class FeaturesDragDropCustomizeDragDropBehavior
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radfiledialogs-features-drag-drop-customize-drag-drop-behavior-example_1_custom_drag_drop_behavior-vb
        Public Class CustomFileBrowserDragDropBehavior
            Inherits FileBrowserDragDropBehavior
            Public Overrides Function CanStartDrag(state As DragDropState) As Boolean
                ' Here we implement the custom logic that checks if the dragged item is a file or a folder.
                Dim draggedFilePath As String = state.DraggedFiles.FirstOrDefault()
                Dim fileAttributes = File.GetAttributes(draggedFilePath)
                If (fileAttributes And FileAttributes.Directory) = FileAttributes.Directory Then
                    Return False
                Else
                    Return MyBase.CanStartDrag(state)
                End If
            End Function
        End Class
        ' << radfiledialogs-features-drag-drop-customize-drag-drop-behavior-example_1_custom_drag_drop_behavior-vb

        Private theOwnerWindow As Window

        ' >> radfiledialogs-features-drag-drop-customize-drag-drop-behavior-example_2_setting_the_custom_behavior-vb
        Private Sub Example2Method()
            Dim openFileDialog As RadOpenFileDialog = New RadOpenFileDialog()
            openFileDialog.Owner = theOwnerWindow
            openFileDialog.DragDropBehavior = New CustomFileBrowserDragDropBehavior()
            openFileDialog.ShowDialog()
        End Sub
        ' << radfiledialogs-features-drag-drop-customize-drag-drop-behavior-example_2_setting_the_custom_behavior-vb
    End Class
End Namespace
