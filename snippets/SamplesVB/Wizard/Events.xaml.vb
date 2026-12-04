Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Wizard
Imports System.Windows

Namespace WpfApplication.SamplesCS.Wizard
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radwizard-events-block_1-vb
        Private Sub wizard_SelectionChanging(sender As Object, e As SelectedPageChangingEventArgs)
            Dim cancel = e.Cancel
            Dim selectionDirection = e.Direction
            Dim newPage = e.NewPage
            Dim oldPage = e.OldPage
        End Sub
        ' << radwizard-events-block_1-vb

        ' >> radwizard-events-block_2-vb
        Private Sub wizard_SelectionChanged(sender As Object, e As SelectedPageChangedEventArgs)
            Dim selectionDirection = e.Direction
            Dim newPage = e.NewPage
            Dim oldPage = e.OldPage
        End Sub
        ' << radwizard-events-block_2-vb

        ' >> radwizard-events-block_3-vb
        Private Sub wizard_Previous(sender As Object, e As NavigationButtonsEventArgs)
            Dim selectedPageIndex = e.SelectedPageIndex
        End Sub

        Private Sub wizard_Next(sender As Object, e As NavigationButtonsEventArgs)
            Dim selectedPageIndex = e.SelectedPageIndex
        End Sub

        Private Sub wizard_Finish(sender As Object, e As NavigationButtonsEventArgs)
            Dim selectedPageIndex = e.SelectedPageIndex
        End Sub

        Private Sub wizard_Help(sender As Object, e As NavigationButtonsEventArgs)
            Dim selectedPageIndex = e.SelectedPageIndex
        End Sub

        Private Sub wizard_Cancel(sender As Object, e As NavigationButtonsEventArgs)
            Dim selectedPageIndex = e.SelectedPageIndex
        End Sub
        ' << radwizard-events-block_3-vb

        ' >> radwizard-events-block_4-vb
        Private Sub wizard_Completing(sender As Object, e As WizardCompletingEventArgs)
            Dim cancel = e.Cancel
            Dim action = e.Action
            Dim selectedPage = e.SelectedPage
        End Sub
        ' << radwizard-events-block_4-vb

        ' >> radwizard-events-block_5-vb
        Private Sub wizard_Completed(sender As Object, e As WizardCompletedEventArgs)
            Dim action = e.Action
            Dim selectedPage = e.SelectedPage
        End Sub
        ' << radwizard-events-block_5-vb

    End Class
End Namespace
