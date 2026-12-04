Imports System.Windows

Namespace WpfApplication.SamplesCS.DataForm
    Public Partial Class GettingStartedCustomizedFields
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub DisableAutoGenerateFields()
            ' >> raddataform-getting-started-customized-fields-example_1_disabling_the_autogeneration_of_fields-vb
            Me.DataForm1.AutoGenerateFields = False
            ' << raddataform-getting-started-customized-fields-example_1_disabling_the_autogeneration_of_fields-vb
        End Sub
    End Class
End Namespace
