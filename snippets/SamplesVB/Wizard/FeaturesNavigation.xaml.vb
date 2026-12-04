Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Wizard
    Public Partial Class FeaturesNavigation
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private page2 As WizardPage = New WizardPage()
        Private page3 As WizardPage = New WizardPage()

        ' >> radwizard-features-navigation-block_2-vb
        Private Sub RadWizard_SelectionChanged(sender As Object, e As SelectedPageChangedEventArgs)
            If e.NewPage Is page2 Then
                CType(sender, RadWizard).SelectedPage = page3
            End If
        End Sub
        ' << radwizard-features-navigation-block_2-vb

        ' >> radwizard-features-navigation-block_4-vb
        Private Sub RadWizard_Finish(sender As Object, e As NavigationButtonsEventArgs)
            CType(sender, RadWizard).SelectedPageIndex = 0
        End Sub
        ' << radwizard-features-navigation-block_4-vb

    End Class
End Namespace
