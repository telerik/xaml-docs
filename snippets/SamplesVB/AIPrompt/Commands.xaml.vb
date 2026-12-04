Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.AIPrompt
    Public Partial Class Commands
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radaiprompt-commands-creating_an_aipromptcommand_instance-vb
        Public Class MyViewModel
            Public Sub New()
                Dim simplifyCommand As AIPromptCommand = New AIPromptCommand() With {
    .Command = New DelegateCommand(AddressOf OnSimplifyCommandExecuted),
    .Text = "Simplify"
}

                MyCommands = New ObservableCollection(Of AIPromptCommandBase)() From {
    simplifyCommand
}
            End Sub

            Public Property MyCommands As ObservableCollection(Of AIPromptCommandBase)

            Private Sub OnSimplifyCommandExecuted(obj As Object)
                MessageBox.Show("SimplifyCommand Executed")
            End Sub
        End Class
        ' << radaiprompt-commands-creating_an_aipromptcommand_instance-vb
    End Class

    ' >> radaiprompt-commands-defining_an_icommand_property_in_the_view_model-vb
    Public Class MyViewModel
        Public Sub New()
            PromptRequestCommand = New DelegateCommand(AddressOf OnPromptRequestCommandExecuted)
        End Sub

        Public Property PromptRequestCommand As ICommand

        Private Sub OnPromptRequestCommandExecuted(obj As Object)
            'Execute your logic here when the PromptRequestCommand of RadAIPrompt is executed
        End Sub
    End Class
    ' << radaiprompt-commands-defining_an_icommand_property_in_the_view_model-vb

End Namespace

Namespace WpfApplication.SamplesCS.AIPrompt.ViewModels
    ' >> radaiprompt-commands-creating_an_aipromptcommandgroup_instance-vb
    Public Class MyViewModel
        Public Sub New()
            Dim simplifyCommand As AIPromptCommand = New AIPromptCommand() With {
    .Command = New DelegateCommand(AddressOf OnSimplifyCommandExecuted),
    .Text = "Simplify"
}

            Dim extendCommand As AIPromptCommand = New AIPromptCommand() With {
    .Command = New DelegateCommand(AddressOf OnExtendCommandExecuted),
    .Text = "Extend"
}

            Dim aIPromptCommandGroup As AIPromptCommandGroup = New AIPromptCommandGroup() With {
    .Text = "Commands group"
}

            Dim commands As List(Of AIPromptCommand) = New List(Of AIPromptCommand)() From {
    simplifyCommand,
    extendCommand
}

            aIPromptCommandGroup.Commands = commands

            MyCommands = New ObservableCollection(Of AIPromptCommandBase)() From {
aIPromptCommandGroup
}
        End Sub

        Public Property MyCommands As ObservableCollection(Of AIPromptCommandBase)

        Private Sub OnSimplifyCommandExecuted(obj As Object)
            MessageBox.Show("SimplifyCommand Executed")
        End Sub

        Private Sub OnExtendCommandExecuted(obj As Object)
            MessageBox.Show("ExtendCommand Executed")
        End Sub
    End Class
    ' << radaiprompt-commands-creating_an_aipromptcommandgroup_instance-vb
End Namespace
