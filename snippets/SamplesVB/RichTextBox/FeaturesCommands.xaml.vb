Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Documents.RichTextBoxCommands
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesCommands
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private NotInheritable Class CommandsSample
            Inherits FeaturesCommands
            ' >> radrichtextbox-features-commands-block_2-vb

            Public Sub New()
                MyBase.InitializeComponent()
                AddHandler Me.radRichTextBox.Commands.ToggleBoldCommand.ToggleStateChanged, AddressOf Me.ToggleBoldCommand_ToggleStateChanged
            End Sub
            Public Sub ToggleBoldCommand_ToggleStateChanged(sender As Object, e As StylePropertyChangedEventArgs(Of Boolean))
                Me.BoldButton.IsChecked = e.NewValue
            End Sub
            ' << radrichtextbox-features-commands-block_2-vb
        End Class

        Private Sub UnregisterSaveCommand()
            ' >> radrichtextbox-features-commands-block_5-vb

            Me.radRichTextBox.RegisteredApplicationCommands.Remove(ApplicationCommands.Save)
            ' << radrichtextbox-features-commands-block_5-vb
        End Sub

        Private Sub RegisterSaveCommand()
            ' >> radrichtextbox-features-commands-block_7-vb

            Me.radRichTextBox.RegisteredApplicationCommands.Add(ApplicationCommands.Save)
            ' << radrichtextbox-features-commands-block_7-vb
        End Sub

        Private Sub SuppressSaveShortcut()
            ' >> radrichtextbox-features-commands-block_9-vb

            AddHandler Me.radRichTextBox.PreviewEditorKeyDown, Sub(sender, e)
                                                                   If Keyboard.IsKeyDown(Key.LeftCtrl) AndAlso e.Key = Key.S Then
                                                                       e.SuppressDefaultAction = True
                                                                   End If
                                                               End Sub
            ' << radrichtextbox-features-commands-block_9-vb
        End Sub

        Private Sub RegisterCommandEvents()
            ' >> radrichtextbox-features-commands-block_11-vb

            AddHandler Me.radRichTextBox.CommandExecuting, AddressOf Me.RadRichTextBox_CommandExecuting
            AddHandler Me.radRichTextBox.CommandExecuted, AddressOf Me.RadRichTextBox_CommandExecuted
            AddHandler Me.radRichTextBox.CommandError, AddressOf Me.RadRichTextBox_CommandError
            ' << radrichtextbox-features-commands-block_11-vb
        End Sub

        Private Sub RadRichTextBox_CommandExecuting(sender As Object, e As CommandExecutingEventArgs)
            radRichTextBox_CommandExecutingMethod(sender, e)
        End Sub

        ' >> radrichtextbox-features-commands-block_13-vb

        Private Sub radRichTextBox_CommandExecutingMethod(sender As Object, e As CommandExecutingEventArgs)
            If TypeOf e.Command Is PasteCommand Then
                ' Process the text
            End If
        End Sub
        ' << radrichtextbox-features-commands-block_13-vb

        ' >> radrichtextbox-features-commands-block_15-vb

        Private Sub radRichTextBox_CommandExecuting1(sender As Object, e As CommandExecutingEventArgs)
            If TypeOf e.Command Is PasteCommand Then
                e.Cancel = True
            End If
        End Sub
        ' << radrichtextbox-features-commands-block_15-vb

        ' >> radrichtextbox-features-commands-block_17-vb

        Private Sub RadRichTextBox_CommandExecuted(sender As Object, e As CommandExecutedEventArgs)
            If TypeOf e.Command Is InsertPictureCommand Then
                ' After inserting an image, ensure that its width is not more than 200px.
                Dim maxWidth As Double = 200

                For Each image In Me.radRichTextBox.Document.EnumerateChildrenOfType(Of ImageInline)()
                    Dim ratio As Double = image.Height / image.Width
                    Me.radRichTextBox.ChangeImageSize(image, New Size(maxWidth, maxWidth * ratio))
                Next
            End If
        End Sub
        ' << radrichtextbox-features-commands-block_17-vb

        ' >> radrichtextbox-features-commands-block_19-vb

        Private Sub RadRichTextBox_CommandError(sender As Object, e As CommandErrorEventArgs)
            ' Log the error 
            e.Handled = True
        End Sub
        ' << radrichtextbox-features-commands-block_19-vb

    End Class
End Namespace
