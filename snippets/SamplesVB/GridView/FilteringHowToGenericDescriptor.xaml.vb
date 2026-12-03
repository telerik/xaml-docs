Imports System.Collections.Generic
Imports System.Windows
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringHowToGenericDescriptor
        Inherits Window
        Public Class Employee
        End Class

        Public Sub New()
            Me.InitializeComponent()

            Dim prospects As List(Of Employee) = New List(Of Employee)()
            ' >> radgridview-filtering-how-to-generic-descriptor-example_3_create_a_generic_filterdescriptor_t-vb
            Dim descriptor = New FilterDescriptor(Of Employee) With {
                .FilteringExpression = Function(e) prospects.Contains(e)
            }
            ' << radgridview-filtering-how-to-generic-descriptor-example_3_create_a_generic_filterdescriptor_t-vb
        End Sub
    End Class
End Namespace
