Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class HowToHowtoUseCommandsWithRadribbonviewButtons
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radribbonview-how-to-howto-use-commands-with-radribbonview-buttons-block_2-vb
        Public Class ButtonViewModel
            Public Sub New()
                MyCommand = New DelegateCommand(Sub(p) Execute(p), Function(p) CanExecute(p))
            End Sub

            Public Property MyCommand As DelegateCommand

            Private Function CanExecute(p As Object) As Boolean
                If p IsNot Nothing Then
                    Return True
                Else
                    Return False
                End If
            End Function

            Private Sub Execute(p As Object)
                Call MessageBox.Show("Executed: " & vbLf & p.ToString())
            End Sub
        End Class
        ' << radribbonview-how-to-howto-use-commands-with-radribbonview-buttons-block_2-vb

        ' >> radribbonview-how-to-howto-use-commands-with-radribbonview-buttons-block_4-vb
        Public Sub SetDataContext()
            DataContext = New ButtonViewModel()
        End Sub
        ' << radribbonview-how-to-howto-use-commands-with-radribbonview-buttons-block_4-vb

    End Class
End Namespace
