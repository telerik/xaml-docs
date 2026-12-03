Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class FeaturesHelpButton
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radribbonview-features-help-button-block_5-vb
        Public Partial Class MainWindow
            Inherits Window
            Public Sub SetDataContext()
                OpenHelpPageCommand = New DelegateCommand(AddressOf ExecuteCommandHandler, AddressOf CanExecuteCommandHandler)
                DataContext = OpenHelpPageCommand
            End Sub

            Public Property OpenHelpPageCommand As DelegateCommand

            Private Function CanExecuteCommandHandler(obj As Object) As Boolean
                ' Implement logic that checks if the button command can be executed 
                Return True
            End Function

            Private Sub ExecuteCommandHandler(obj As Object)
                ' Implement the logic that should be executed when the button is clicked 
                MessageBox.Show("Help Command Executed")
            End Sub
        End Class
        ' << radribbonview-features-help-button-block_5-vb

    End Class
End Namespace
