Imports System.Windows
Imports Telerik.Windows.Controls.Data.PropertyGrid
Imports System.Windows.Controls
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class FeaturesModalEditor
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpropertygrid-features-modal-editor-block_1-vb
        Public Class CharacterInfo
            Public Property ProtagonistName As String
        End Class
        ' << radpropertygrid-features-modal-editor-block_1-vb
        Friend Class Wrapper44
            ' >> radpropertygrid-features-modal-editor-block_3-vb
            Public Class CharacterInfo
                <Editor(GetType(TextBox), "Text", EditorStyle.Modal)>
                Public Property ProtagonistName As String
            End Class
            ' << radpropertygrid-features-modal-editor-block_3-vb
        End Class


        ' >> radpropertygrid-features-modal-editor-block_5-vb
        Private Sub RadPropertyGrid_FieldLoaded(sender As Object, e As FieldEventArgs)
            Dim modalEditor = TryCast(e.Field.Content, ModalEditor)

            If modalEditor IsNot Nothing Then
                modalEditor.Foreground = Brushes.White
                modalEditor.Background = Brushes.Orange
            End If
        End Sub
        ' << radpropertygrid-features-modal-editor-block_5-vb

        ' >> radpropertygrid-features-modal-editor-block_7-vb
        Private Sub PropertyGrid_FieldLoaded(sender As Object, e As FieldEventArgs)
            Dim modalEditor = TryCast(e.Field.Content, ModalEditor)

            If modalEditor IsNot Nothing Then
                modalEditor.WindowStartupLocation = WindowStartupLocation.Manual
                modalEditor.WindowTop = 500
                modalEditor.WindowLeft = 250
            End If
        End Sub
        ' << radpropertygrid-features-modal-editor-block_7-vb

    End Class
End Namespace
