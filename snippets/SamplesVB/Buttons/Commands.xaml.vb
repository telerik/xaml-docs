Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Buttons
    Public Partial Class Commands
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radbuttons-commands-block_1-vb
        Public Class SampleViewModel
            Public Sub New()
                MyCommand = New DelegateCommand(AddressOf OnCommandExecuted)
            End Sub
            Public Property MyCommand As ICommand

            Private Sub OnCommandExecuted(obj As Object)
                MessageBox.Show("MyCommand Executed")
            End Sub
        End Class
        ' << radbuttons-commands-block_1-vb

        ' >> radbuttons-commands-block_2-vb
        Public Sub Example()
            Me.InitializeComponent()
            DataContext = New SampleViewModel()
        End Sub
        ' << radbuttons-commands-block_2-vb
    End Class
End Namespace
