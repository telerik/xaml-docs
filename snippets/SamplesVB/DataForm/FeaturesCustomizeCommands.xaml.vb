Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Data.DataForm
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.DataForm
    Public Partial Class FeaturesCustomizeCommands
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private DataForm As RadDataForm
    End Class

    Friend Interface IExecuteLogicMethods
        ' >> raddataform-features-customize-commands-example_1_the_iexecutelogicmethods-vb
        Sub MoveCurrentToFirst()
        Sub MoveCurrentToLast()
        Sub MoveCurrentToNext()
        Sub MoveCurrentToPrevious()
        Sub BeginEdit()
        Sub CommitEdit()
        Sub Delete()
        Sub CancelEdit()
        Sub AddNew()
        ' << raddataform-features-customize-commands-example_1_the_iexecutelogicmethods-vb
    End Interface

    Friend Interface ICanExecuteLogicMethods
        ' >> raddataform-features-customize-commands-example_2_the_icanexecutelogicmethods-vb
        Function CanMoveCurrentToFirstExecute() As Boolean
        Function CanMoveCurrentToLastExecute() As Boolean
        Function CanMoveCurrentToNextExecute() As Boolean
        Function CanMoveCurrentToPreviousExecute() As Boolean
        Function CanBeginEditExecute() As Boolean
        Function CanCommitEditExecute() As Boolean
        Function CanDeleteExecute() As Boolean
        Function CanCancelEditExecute() As Boolean
        Function CanAddNewExecute() As Boolean
        ' << raddataform-features-customize-commands-example_2_the_icanexecutelogicmethods-vb
    End Interface

    ' >> raddataform-features-customize-commands-example_3_defining_a_custom_commandprovider-vb
    Public Class CustomCommandProvider
        Inherits DataFormCommandProvider
        Public Sub New()
            MyBase.New(Nothing)
        End Sub
        Public Sub New(dataForm As RadDataForm)
            MyBase.New(dataForm)
            Me.DataForm = dataForm
        End Sub
        '. . .
    End Class
    ' << raddataform-features-customize-commands-example_3_defining_a_custom_commandprovider-vb

    Public Class CustomCommandProviderExtended
        Inherits CustomCommandProvider
        ' >> raddataform-features-customize-commands-example_4_customizing_movecurrenttonext_and_movecurrenttoprevious-vb
        Protected Overrides Sub MoveCurrentToNext()
            If DataForm IsNot Nothing Then
                DataForm.MoveCurrentToNext()
                DataForm.BeginEdit()
            End If
        End Sub
        Protected Overrides Sub MoveCurrentToPrevious()
            If DataForm IsNot Nothing Then
                DataForm.MoveCurrentToPrevious()
                DataForm.BeginEdit()
            End If
        End Sub
        ' << raddataform-features-customize-commands-example_4_customizing_movecurrenttonext_and_movecurrenttoprevious-vb

        ' >> raddataform-features-customize-commands-example_5_customizing_commitedit_and_canceledit-vb
        Protected Overrides Sub CommitEdit()
            Dim result = MessageBox.Show("Commit changes for the current edit item?", "CommitEdit confirmation", MessageBoxButton.OKCancel)
            If result = MessageBoxResult.OK Then
                If DataForm IsNot Nothing AndAlso DataForm.ValidateItem() Then
                    DataForm.CommitEdit()
                End If
            End If
        End Sub
        Protected Overrides Sub CancelEdit()
            Dim result = MessageBox.Show("Cancel changes for the current edit item?", "CancelEdit confirmation", MessageBoxButton.OKCancel)
            If result = MessageBoxResult.OK Then
                If DataForm IsNot Nothing Then
                    DataForm.CancelEdit()
                End If
            End If
        End Sub
        ' << raddataform-features-customize-commands-example_5_customizing_commitedit_and_canceledit-vb
    End Class

    Public Partial Class FeaturesCustomizeCommands
        Private Sub SetCommandProviderExample6()
            ' >> raddataform-features-customize-commands-example_6_set_the_commandprovider_property-vb
            Me.RadDataForm1.CommandProvider = New CustomCommandProvider(Me.RadDataForm1)
            ' << raddataform-features-customize-commands-example_6_set_the_commandprovider_property-vb
        End Sub

        ' >> raddataform-features-customize-commands-example_7_executing_a_sequence_of_commands-vb
        Private Sub Button1_Click(sender As Object, e As RoutedEventArgs)
            Dim moveToNextCommand = TryCast(RadDataFormCommands.MoveCurrentToNext, RoutedUICommand)
            Dim editCommand = TryCast(RadDataFormCommands.BeginEdit, RoutedUICommand)
            moveToNextCommand.Execute(Nothing, DataForm)
            editCommand.Execute(Nothing, DataForm)
        End Sub
        ' << raddataform-features-customize-commands-example_7_executing_a_sequence_of_commands-vb
    End Class
End Namespace
