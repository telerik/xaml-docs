Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.CardView

Namespace WpfApplication.SamplesCS.CardView
    Public Partial Class Commands
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radcardview-commands-block_4-vb
            Me.cardView.KeyboardCommandProvider = New CustomKeyboardCommandProvider(Me.cardView)
            ' << radcardview-commands-block_4-vb
        End Sub

        ' >> radcardview-commands-block_1-vb
        Private Sub Button1_Click(sender As Object, e As RoutedEventArgs)
            Dim moveDownCommand = TryCast(RadCardViewCommands.MoveDown, RoutedUICommand)
            Dim collapseCommand = TryCast(RadCardViewCommands.CollapseCardViewItem, RoutedUICommand)
            moveDownCommand.Execute(Nothing, Me.cardView)
            collapseCommand.Execute(Nothing, Me.cardView)
        End Sub
        ' << radcardview-commands-block_1-vb

        ' >> radcardview-commands-block_2-vb
        Private Sub Button2_Click(sender As Object, e As RoutedEventArgs)
            Me.cardView.PendingCommands.Add(RadCardViewCommands.MoveDown)
            Me.cardView.PendingCommands.Add(RadCardViewCommands.CollapseCardViewItem)
            Me.cardView.ExecutePendingCommand()
        End Sub
        ' << radcardview-commands-block_2-vb

        ' >> radcardview-commands-block_3-vb
        Public Class CustomKeyboardCommandProvider
            Inherits DefaultKeyboardCommandProvider
            Private parentCardView As RadCardView

            Public Sub New(cardView As RadCardView)
                MyBase.New(cardView)
                parentCardView = cardView
            End Sub

            Public Overrides Function ProvideCommandsForKey(key As Key) As IEnumerable(Of ICommand)
                Dim commandsToExecute As List(Of ICommand) = MyBase.ProvideCommandsForKey(key).ToList()

                If key = Key.Enter Then
                    commandsToExecute.Clear()
                    commandsToExecute.Add(RadCardViewCommands.CommitEdit)
                    commandsToExecute.Add(RadCardViewCommands.MoveNext)
                    commandsToExecute.Add(RadCardViewCommands.BeginEdit)
                End If

                Return commandsToExecute
            End Function
        End Class
        ' << radcardview-commands-block_3-vb


    End Class
End Namespace
