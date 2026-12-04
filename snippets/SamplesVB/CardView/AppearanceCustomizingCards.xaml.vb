Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.CardView
    Public Partial Class AppearanceCustomizingCards
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        ' >> radcardview-appearance-customizing-cards-example_6_execute_radcardview_commands-xaml
        Private Sub OnCardBeginEdit(sender As Object, e As MouseButtonEventArgs)
            ' start editing
            Me.cardView.PendingCommands.Add(RadCardViewCommands.BeginEdit)
            Me.cardView.ExecutePendingCommand()
        End Sub

        Private Sub OnCardCommitEdit(sender As Object, e As MouseButtonEventArgs)
            ' commit edit
            Me.cardView.PendingCommands.Add(RadCardViewCommands.CommitEdit)
            Me.cardView.ExecutePendingCommand()
        End Sub
        ' << radcardview-appearance-customizing-cards-example_6_execute_radcardview_commands-xaml
    End Class
End Namespace
