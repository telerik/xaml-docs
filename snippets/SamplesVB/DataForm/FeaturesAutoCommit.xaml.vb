Imports System.Windows

Namespace WpfApplication.SamplesCS.DataForm
    Public Partial Class FeaturesAutoCommit
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub EnableAutoCommit()
            ' >> raddataform-features-auto-commit-block_2-vb
            Me.radDataForm.AutoCommit = True
            ' << raddataform-features-auto-commit-block_2-vb
        End Sub

        Private Sub DisableAutoCommit()
            ' >> raddataform-features-auto-commit-block_4-vb
            Me.radDataForm.AutoCommit = False
            ' << raddataform-features-auto-commit-block_4-vb
        End Sub
    End Class
End Namespace
