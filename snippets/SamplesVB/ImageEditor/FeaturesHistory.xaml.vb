Imports System
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Media.Imaging.History

Namespace WpfApplication.SamplesCS.ImageEditor
    Public Partial Class FeaturesHistory
        Inherits Window
        Private imageEditor As RadImageEditor
        Private imageEditorUI As RadImageEditorUI
        Public Sub New()
            Me.InitializeComponent()
            ' >> radimageeditor-features-history-example_1_undo_a_command-vb
            imageEditor.Undo()
            ' << radimageeditor-features-history-example_1_undo_a_command-vb

            ' >> radimageeditor-features-history-example_2_undo_a_command-vb
            imageEditorUI.ImageEditor.Undo()
            ' << radimageeditor-features-history-example_2_undo_a_command-vb

            ' >> radimageeditor-features-history-example_3_subscribe_to_currentimagechanged-vb
            AddHandler imageEditorUI.ImageEditor.History.CurrentImageChanged, AddressOf History_CurrentImageChanged
            ' << radimageeditor-features-history-example_3_subscribe_to_currentimagechanged-vb
        End Sub
        ' >> radimageeditor-features-history-example_4_handle_currentimagechanged-vb
        Private hasImageBeenChanged As Boolean
        Private Sub History_CurrentImageChanged(sender As Object, e As EventArgs)
            Dim history = CType(sender, ImageHistory)
            If Not history.CanRedo AndAlso Not history.CanUndo Then
                hasImageBeenChanged = True
            Else
                hasImageBeenChanged = False
            End If
        End Sub
        ' << radimageeditor-features-history-example_4_handle_currentimagechanged-vb
    End Class
End Namespace
