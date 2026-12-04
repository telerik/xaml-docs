Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.RadialMenu
    Public Partial Class CommandsRadialmenuitem
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

    End Class

    ' >> radradialmenu-commands-radialmenuitem-block_1-vb
    Public Class CustomItemCommand
        Implements ICommand
        Public Function CanExecute(parameter As Object) As Boolean Implements ICommand.CanExecute
            Dim radialMenuItem = TryCast(parameter, RadRadialMenuItem)
            If radialMenuItem IsNot Nothing Then
                ' perform custom logic here
            End If
            Return True
        End Function

        Public Sub Execute(parameter As Object) Implements ICommand.Execute
            Dim radialMenuItem = TryCast(parameter, RadRadialMenuItem)
            If radialMenuItem IsNot Nothing Then
                ' perform custom logic here                
            End If
        End Sub

        Public Event CanExecuteChanged As EventHandler Implements ICommand.CanExecuteChanged
    End Class
    ' << radradialmenu-commands-radialmenuitem-block_1-vb
End Namespace
