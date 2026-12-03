Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.OfficeNavigationBar
    Public Partial Class NavigationOptions
        Inherits Window
        Private radOfficeNavigationBar As RadOfficeNavigationBar = New RadOfficeNavigationBar()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1Method()
            ' >> radofficenavigationbar-navigation-options-block_1-vb
            Dim resetCommand = radOfficeNavigationBar.OfficeNavigationBarDialogViewModel.ResetCommand
            resetCommand.Execute(Nothing)
            ' << radofficenavigationbar-navigation-options-block_1-vb
        End Sub

    End Class
End Namespace
