Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Controls.Primitives

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class GettingStartedFormattingViaASampleUi
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radRichTextBox As RadRichTextBox = New RadRichTextBox()

        ' >> radrichtextbox-getting-started-formatting-via-a-sample-ui-block_3-vb
        Private Sub BoldButton_Click(sender As Object, e As RoutedEventArgs)
            radRichTextBox.ToggleBold()
            radRichTextBox.Focus() 'return focus to the control
        End Sub
        Private Sub ItalicButton_Click(sender As Object, e As RoutedEventArgs)
            radRichTextBox.ToggleItalic()
            radRichTextBox.Focus() 'return focus to the control
        End Sub
        Private Sub UnderlineButton_Click(sender As Object, e As RoutedEventArgs)
            radRichTextBox.ToggleUnderline()
            radRichTextBox.Focus() 'return focus to the control
        End Sub
        ' << radrichtextbox-getting-started-formatting-via-a-sample-ui-block_3-vb

        Private Sub SubscribeToToggleChanges()
            ' >> radrichtextbox-getting-started-formatting-via-a-sample-ui-block_5-vb

            Me.InitializeComponent()
            AddHandler radRichTextBox.Commands.ToggleBoldCommand.ToggleStateChanged, New EventHandler(Of Telerik.Windows.Documents.RichTextBoxCommands.StylePropertyChangedEventArgs(Of Boolean))(AddressOf ToggleCommand_ToggleStateChanged)
            AddHandler radRichTextBox.Commands.ToggleItalicCommand.ToggleStateChanged, New EventHandler(Of Telerik.Windows.Documents.RichTextBoxCommands.StylePropertyChangedEventArgs(Of Boolean))(AddressOf ToggleCommand_ToggleStateChanged)
            AddHandler radRichTextBox.Commands.ToggleUnderlineCommand.ToggleStateChanged, New EventHandler(Of Telerik.Windows.Documents.RichTextBoxCommands.StylePropertyChangedEventArgs(Of Boolean))(AddressOf ToggleCommand_ToggleStateChanged)
        End Sub

        Private Sub ToggleCommand_ToggleStateChanged(sender As Object, e As Telerik.Windows.Documents.RichTextBoxCommands.StylePropertyChangedEventArgs(Of Boolean))
            Dim button As ToggleButton = TryCast(sender, ToggleButton)
            If button IsNot Nothing Then
                button.IsChecked = e.NewValue
            End If
        End Sub
        ' << radrichtextbox-getting-started-formatting-via-a-sample-ui-block_5-vb

    End Class
End Namespace
