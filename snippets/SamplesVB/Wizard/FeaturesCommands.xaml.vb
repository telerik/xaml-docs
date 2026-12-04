Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Wizard

Namespace WpfApplication.SamplesCS.Wizard
    Public Partial Class FeaturesCommands
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private wizard As RadWizard

        ' >> radwizard-features-commands-block_4-vb
        Private Sub RadButton_Click(sender As Object, e As RoutedEventArgs)
            Dim moveCurrentToNextCommand = TryCast(RadWizardCommands.MoveCurrentToNext, RoutedUICommand)
            moveCurrentToNextCommand.Execute(Nothing, wizard)
        End Sub
        ' << radwizard-features-commands-block_4-vb


    End Class

    ' >> radwizard-features-commands-block_6-vb
    Public Class CustomCommandProvider
        Inherits WizardCommandProvider
        Public Sub New()
            MyBase.New(Nothing)
        End Sub

        Public Sub New(wizard As RadWizard)
            MyBase.New(wizard)
        End Sub

        Protected Overrides Sub Finish()
            ' prevent finish
            If MessageBox.Show("Are you sure?", "Question", MessageBoxButton.YesNo, MessageBoxImage.Warning) = MessageBoxResult.No Then
            Else
                MyBase.Finish()
            End If

        End Sub
    End Class
    ' << radwizard-features-commands-block_6-vb

End Namespace
