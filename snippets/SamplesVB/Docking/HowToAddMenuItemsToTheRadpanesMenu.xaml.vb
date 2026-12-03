Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Input
Imports System.Linq

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class HowToAddMenuItemsToTheRadpanesMenu
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.Docking.RadpanesMenuExample1
    ' >> raddocking-how-to-add-menu-items-to-the-radpanes-menu-example_1_create_singleton_command_property-vb
    Public Class CustomRadDockingCommands
        Private Shared closeAllPanesButThisCommandField As RoutedUICommand
        Public Shared ReadOnly Property CloseAllPanesButThisCommand As RoutedUICommand
            Get
                If closeAllPanesButThisCommandField Is Nothing Then
                    closeAllPanesButThisCommandField = New RoutedUICommand("Close all panes but this!", "CloseAllPanesButThisCommand", GetType(RadDockingCommands))
                End If
                Return closeAllPanesButThisCommandField
            End Get
        End Property
    End Class
    ' << raddocking-how-to-add-menu-items-to-the-radpanes-menu-example_1_create_singleton_command_property-vb
End Namespace

Namespace WpfApplication.SamplesCS.Docking.RadpanesMenuExample3
    ' >> raddocking-how-to-add-menu-items-to-the-radpanes-menu-example_3_implement_execute_and_canexecute_methods-vb
    Public Class CustomRadDockingCommands
        Private Shared closeAllPanesButThisCommandField As RoutedUICommand
        Public Shared ReadOnly Property CloseAllPanesButThisCommand As RoutedUICommand
            Get
                If closeAllPanesButThisCommandField Is Nothing Then
                    closeAllPanesButThisCommandField = New RoutedUICommand("Close all panes but this!", "CloseAllPanesButThisCommand", GetType(RadDockingCommands))
                End If
                Return closeAllPanesButThisCommandField
            End Get
        End Property

        Public Shared Sub OnCloseAllPanesButThis(sender As Object, e As ExecutedRoutedEventArgs)
            Dim pane As RadPane = TryCast(e.Parameter, RadPane)
            If pane IsNot Nothing Then
                Dim paneGroup = pane.PaneGroup
                If paneGroup IsNot Nothing Then
                    Dim panesToClose As IEnumerable(Of RadPane) = paneGroup.EnumeratePanes().Where(Function(x) Not x.IsHidden AndAlso x.IsPinned)
                    For Each paneToClose In panesToClose
                        If paneToClose IsNot pane Then
                            paneToClose.IsHidden = True
                        End If
                    Next
                End If
            End If
        End Sub

        Public Shared Sub OnCloseAllPanesButThisCanExecute(sender As Object, e As CanExecuteRoutedEventArgs)
            e.CanExecute = False
            Dim paneGroup As RadPaneGroup = TryCast(sender, RadPaneGroup)
            If paneGroup IsNot Nothing Then
                Dim childrenCount As Integer = paneGroup.EnumeratePanes().Count(Function(x) Not x.IsHidden AndAlso x.IsPinned)

                If childrenCount > 1 Then
                    e.CanExecute = True
                Else
                    e.CanExecute = False
                End If
            End If
        End Sub
    End Class
    ' << raddocking-how-to-add-menu-items-to-the-radpanes-menu-example_3_implement_execute_and_canexecute_methods-vb
End Namespace

Namespace WpfApplication.SamplesCS.Docking
    ' >> raddocking-how-to-add-menu-items-to-the-radpanes-menu-example_4_register_closeallpanesbutthiscommand_custom_command-vb
    Public Class CustomRadDockingCommands
        Private Shared closeAllPanesButThisCommandField As RoutedUICommand

        Public Shared ReadOnly Property CloseAllPanesButThisCommand As RoutedUICommand
            Get
                If closeAllPanesButThisCommandField Is Nothing Then
                    closeAllPanesButThisCommandField = New RoutedUICommand("Close all panes but this!", "CloseAllPanesButThisCommand", GetType(RadDockingCommands))
                End If
                Return closeAllPanesButThisCommandField
            End Get
        End Property
        Shared Sub New()
            Call CommandManager.RegisterClassCommandBinding(GetType(RadPaneGroup), New CommandBinding(CloseAllPanesButThisCommand, AddressOf OnCloseAllPanesButThis, AddressOf OnCloseAllPanesButThisCanExecute))
        End Sub

        Public Shared Sub OnCloseAllPanesButThis(sender As Object, e As ExecutedRoutedEventArgs)
            Dim pane As RadPane = TryCast(e.Parameter, RadPane)
            If pane IsNot Nothing Then
                Dim paneGroup = pane.PaneGroup
                If paneGroup IsNot Nothing Then
                    Dim panesToClose As IEnumerable(Of RadPane) = paneGroup.EnumeratePanes().Where(Function(x) Not x.IsHidden AndAlso x.IsPinned)
                    For Each paneToClose In panesToClose
                        If paneToClose IsNot pane Then
                            paneToClose.IsHidden = True
                        End If
                    Next
                End If
            End If
        End Sub

        Public Shared Sub OnCloseAllPanesButThisCanExecute(sender As Object, e As CanExecuteRoutedEventArgs)
            e.CanExecute = False
            Dim paneGroup As RadPaneGroup = TryCast(sender, RadPaneGroup)
            If paneGroup IsNot Nothing Then
                Dim childrenCount As Integer = paneGroup.EnumeratePanes().Count(Function(x) Not x.IsHidden AndAlso x.IsPinned)

                If childrenCount > 1 Then
                    e.CanExecute = True
                Else
                    e.CanExecute = False
                End If
            End If
        End Sub
    End Class
    ' << raddocking-how-to-add-menu-items-to-the-radpanes-menu-example_4_register_closeallpanesbutthiscommand_custom_command-vb
End Namespace

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class HowToAddMenuItemsToTheRadpanesMenu
        Private Sub SetContextMenuTemplateToNull()
            ' >> raddocking-how-to-add-menu-items-to-the-radpanes-menu-example_6_set_contextmenutemplate_property_to_null_in_code_behind-vb
            Me.radPane.ContextMenuTemplate = Nothing
            ' << raddocking-how-to-add-menu-items-to-the-radpanes-menu-example_6_set_contextmenutemplate_property_to_null_in_code_behind-vb
        End Sub
    End Class
End Namespace
