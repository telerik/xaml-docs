Imports System.Windows
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesKeyboardSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radrichtextbox-features-keyboard-support-block_4-vb
            Me.radRichTextBox.RegisteredApplicationCommands.Remove(ApplicationCommands.[New])
            ' << radrichtextbox-features-keyboard-support-block_4-vb

            ' >> radrichtextbox-features-keyboard-support-block_7-vb

            AddHandler Me.radRichTextBox.PreviewEditorKeyDown, Sub(sender, args)
                                                                   If Keyboard.Modifiers.HasFlag(ModifierKeys.Alt) AndAlso Keyboard.Modifiers.HasFlag(ModifierKeys.Control) AndAlso args.Key = Key.E Then
                                                                       args.SuppressDefaultAction = True
                                                                       args.OriginalArgs.Handled = True
                                                                       Me.radRichTextBox.Insert("€")
                                                                   End If
                                                               End Sub
            ' << radrichtextbox-features-keyboard-support-block_7-vb
        End Sub
    End Class
End Namespace
