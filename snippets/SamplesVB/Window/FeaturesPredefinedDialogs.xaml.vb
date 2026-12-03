Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RadWindowCode
    Public Partial Class FeaturesPredefinedDialogs
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radwindow-features-predefined-dialogs-block_18-vb
            Dim parameters As DialogParameters = New DialogParameters()
            parameters.Content = "Are you sure?"
            parameters.DefaultFocusedButton = ResponseButton.Cancel
            RadWindow.Confirm(parameters)
            ' << radwindow-features-predefined-dialogs-block_18-vb

            ' >> radwindow-features-predefined-dialogs-block_4-vb
            RadWindow.Alert("Hello")
            ' << radwindow-features-predefined-dialogs-block_4-vb
        End Sub


        ' >> radwindow-features-predefined-dialogs-block_2-vb
        Private Sub ShowAlert()
            Call RadWindow.Alert(New DialogParameters() With {
    .Content = "Hello",
    .Closed = AddressOf OnClosed
})
        End Sub
        Private Sub OnClosed(sender As Object, e As WindowClosedEventArgs)
            Dim result = e.DialogResult
            If result = True Then
                ' handle confirmation
            End If
        End Sub
        ' << radwindow-features-predefined-dialogs-block_2-vb


        Friend Class Wrapper
            ' >> radwindow-features-predefined-dialogs-block_6-vb
            Public Sub ShowAlert()
                Call RadWindow.Alert("Hello", New EventHandler(Of WindowClosedEventArgs)(AddressOf OnClosed))
            End Sub
            Private Sub OnClosed(sender As Object, e As WindowClosedEventArgs)
                Dim result = e.DialogResult
                If result = True Then
                    ' handle confirmation
                End If
            End Sub
            ' << radwindow-features-predefined-dialogs-block_6-vb
        End Class

        Friend Class Wrapper2
            ' >> radwindow-features-predefined-dialogs-block_8-vb

            Private Sub ShowConfirm()
                Call RadWindow.Confirm(New DialogParameters() With {
    .Content = "Are you sure ?",
    .Closed = AddressOf OnClosed
})
            End Sub
            Private Sub OnClosed(sender As Object, e As WindowClosedEventArgs)
                Dim result = e.DialogResult
                If result = True Then
                    ' handle confirmation
                End If
            End Sub
            ' << radwindow-features-predefined-dialogs-block_8-vb
        End Class

        Friend Class Wrapper6
            ' >> radwindow-features-predefined-dialogs-block_10-vb
            Public Sub ShowConfirm()
                Call RadWindow.Confirm("Are you sure?", New EventHandler(Of WindowClosedEventArgs)(AddressOf OnClosed))
            End Sub
            Private Sub OnClosed(sender As Object, e As WindowClosedEventArgs)
                Dim result = e.DialogResult
                If result = True Then
                    ' handle confirmation
                End If
            End Sub
            ' << radwindow-features-predefined-dialogs-block_10-vb
        End Class


        Friend Class Wrapper5
            ' >> radwindow-features-predefined-dialogs-block_12-vb
            Private Sub ShowPrompt()
                Call RadWindow.Prompt(New DialogParameters() With {
    .Content = "Enter your name:",
    .Closed = AddressOf OnClosed
})
            End Sub
            Private Sub OnClosed(sender As Object, e As WindowClosedEventArgs)
                Dim result = e.PromptResult
                Dim message = "Hello " & result & "!"
            End Sub
            ' << radwindow-features-predefined-dialogs-block_12-vb
        End Class
        Friend Class Wrapper4
            ' >> radwindow-features-predefined-dialogs-block_14-vb
            Public Sub ShowPrompt()
                Call RadWindow.Prompt("Enter your name:", New EventHandler(Of WindowClosedEventArgs)(AddressOf OnClosed))
            End Sub
            Private Sub OnClosed(sender As Object, e As WindowClosedEventArgs)
                Dim result = e.PromptResult
                Dim message = "Hello " & result & "!"
            End Sub
            ' << radwindow-features-predefined-dialogs-block_14-vb
        End Class

        Friend Class Wrapper3
            ' >> radwindow-features-predefined-dialogs-block_16-vb
            Public Sub ShowPrompt()
                Call RadWindow.Prompt("Enter your name:", New EventHandler(Of WindowClosedEventArgs)(AddressOf OnClosed), "John Doe")
            End Sub
            Private Sub OnClosed(sender As Object, e As WindowClosedEventArgs)
                Dim result = e.PromptResult
                Dim message = "Hello " & result & "!"
            End Sub
            ' << radwindow-features-predefined-dialogs-block_16-vb
        End Class

    End Class
End Namespace
