Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.PasswordBox
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpasswordbox-getting-started-block_4-vb
        Public Class ViewModel
            Public Property LoginCommand As System.Windows.Input.ICommand
            Public Sub New()
                LoginCommand = New DelegateCommand(AddressOf OnLoginCommand_Executed)
            End Sub

            Private Sub OnLoginCommand_Executed(obj As Object)
                Dim passwordBox = TryCast(obj, RadPasswordBox)
                If passwordBox IsNot Nothing Then
                    ' actual entered password
                    Dim password = passwordBox.Password
                End If
            End Sub
        End Class
        ' << radpasswordbox-getting-started-block_4-vb

        Public Class DelegateCommand
            Implements System.Windows.Input.ICommand
            Private ReadOnly executeField As Action(Of Object)

            Public Sub New(execute As Action(Of Object))
                executeField = execute
            End Sub

            Public Event CanExecuteChanged As EventHandler Implements System.Windows.Input.ICommand.CanExecuteChanged

            Public Function CanExecute(parameter As Object) As Boolean Implements System.Windows.Input.ICommand.CanExecute
                Return True
            End Function

            Public Sub Execute(parameter As Object) Implements System.Windows.Input.ICommand.Execute
                executeField(parameter)
            End Sub
        End Class

    End Class
End Namespace
