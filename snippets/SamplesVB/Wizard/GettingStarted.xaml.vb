Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Wizard
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetupWizard()
            ' >> radwizard-getting-started-block_3-vb
            Dim wizard As RadWizard = New RadWizard()
            ' << radwizard-getting-started-block_3-vb

            ' >> radwizard-getting-started-block_6-vb
            wizard.WizardPages.Add(New WizardPage() With {
                .Content = "My Wizard Page Content"
            })
            ' << radwizard-getting-started-block_6-vb

        End Sub
    End Class
End Namespace
