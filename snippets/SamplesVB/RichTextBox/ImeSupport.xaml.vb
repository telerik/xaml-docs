Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Documents.UI

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class ImeSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Public Partial Class MainWindow
            Private radRichTextBox As RadRichTextBox = New RadRichTextBox()
        End Class

        Private Sub SetCaretFactory()
            ' >> radrichtextbox-ime-support-block_8-vb
            radRichTextBox.CaretFactory = New SogouCaretFactory()
            ' << radrichtextbox-ime-support-block_8-vb
        End Sub

        ' >> radrichtextbox-ime-support-block_2-vb
        Public Sub SubscribeToLoadedEvent()
            AddHandler radRichTextBox.Loaded, AddressOf RadRichTextBox_Loaded
        End Sub

        Private Sub RadRichTextBox_Loaded(sender As Object, e As RoutedEventArgs)
            radRichTextBox.UsePreviousVersionOfMicrosoftIme = True
        End Sub

        ' << radrichtextbox-ime-support-block_2-vb

        ' >> radrichtextbox-ime-support-block_4-vb
        Public Class SogouCaret
            Inherits Caret
            Protected Overrides Sub OnTextInputStart(sender As Object, e As TextCompositionEventArgs)
                MyBase.OnTextInputStart(sender, e)
            End Sub

            Protected Overrides Sub OnTextInputUpdate(sender As Object, e As TextCompositionEventArgs)
                MyBase.OnTextInputUpdate(sender, e)
            End Sub

            Protected Overrides Sub OnTextInput(e As TextCompositionEventArgs)
                MyBase.OnTextInput(e)
            End Sub
        End Class
        ' << radrichtextbox-ime-support-block_4-vb

        ' >> radrichtextbox-ime-support-block_6-vb
        Public Class SogouCaretFactory
            Implements ICaretFactory
            Public Function CreateCaret() As Caret Implements ICaretFactory.CreateCaret
                Return New SogouCaret()
            End Function
        End Class
        ' << radrichtextbox-ime-support-block_6-vb
    End Class
End Namespace
