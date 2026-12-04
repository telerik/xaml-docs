Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.Data.PropertyGrid

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class FeaturesDatatemplateselector
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub


    End Class
    Public Class Department
    End Class

    ' >> radpropertygrid-features-datatemplateselector-block_1-vb
    Public Class Customer
        Public Property FirstName As String
        Public Property LastName As String
        Public Property PhoneNumber As String
        Public Property Department As Department
    End Class

    Public Class FieldTemplateSelector
        Inherits DataTemplateSelector
        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim propDef As PropertyDefinition = TryCast(item, PropertyDefinition)
            If Equals(propDef.DisplayName, "PhoneNumber") Then
                Return PhoneNumberDataTemplate
            End If
            If propDef.SourceProperty.PropertyType Is GetType(String) Then
                Return StringDataTemplate
            End If
            Return Nothing
        End Function

        Public Property PhoneNumberDataTemplate As DataTemplate
        Public Property StringDataTemplate As DataTemplate
    End Class
    ' << radpropertygrid-features-datatemplateselector-block_1-vb
End Namespace
