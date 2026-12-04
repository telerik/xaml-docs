Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.CardView
    Public Partial Class FeaturesDatafielddescriptors
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcardview-features-datafielddescriptors-example_1_canceling_the_generation_of_a_descriptor_for_a_property_named_lastname-vb
        Private Sub cardView_AutoGeneratingDataFieldDescriptor(sender As Object, e As CardViewAutoGeneratingDataFieldDescriptorEventArgs)
            If e.DataFieldDescriptor.Header.Equals("LastName") Then
                e.Cancel = True
            End If
        End Sub
        ' << radcardview-features-datafielddescriptors-example_1_canceling_the_generation_of_a_descriptor_for_a_property_named_lastname-vb
    End Class
End Namespace
