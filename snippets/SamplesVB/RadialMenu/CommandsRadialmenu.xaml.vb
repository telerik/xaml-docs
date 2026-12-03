Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.RadialMenu
Imports Telerik.Windows.Controls.RadialMenu.Commands

Namespace WpfApplication.SamplesCS.RadialMenu
    Public Partial Class CommandsRadialmenu
        Inherits Window
        Private menuItem As RadRadialMenuItem = New RadRadialMenuItem()
        Private radialMenu As RadRadialMenu = New RadRadialMenu()

        Public Sub New()
            Me.InitializeComponent()
            ' >> radradialmenu-commands-radialmenu-block_1-vb
            Dim context As NavigateContext = New NavigateContext(menuItem)
            radialMenu.CommandService.ExecuteCommand(CommandId.NavigateToView, context)
            ' << radradialmenu-commands-radialmenu-block_1-vb
        End Sub



    End Class

    ' >> radradialmenu-commands-radialmenu-block_2-vb
    Public Class CustomMenuCommand
        Inherits RadialMenuCommand
        Public Sub New()
            Id = CommandId.NavigateToView
        End Sub

        Public Overrides Sub Execute(parameter As Object)
            MyBase.Execute(parameter)
            Dim context = TryCast(parameter, NavigateContext)
            Dim source = context.MenuItemSource ' parent menu item
            Dim target = context.MenuItemTarget ' current menu item

            ' put your custom command logic here

            Owner.CommandService.ExecuteDefaultCommand(CommandId.NavigateToView, context)
        End Sub

        Public Overrides Function CanExecute(parameter As Object) As Boolean
            Return True
        End Function
    End Class
    ' << radradialmenu-commands-radialmenu-block_2-vb
End Namespace
