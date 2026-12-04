Imports System.Windows

Namespace WpfApplication.SamplesCS.AutoCompleteBox
    Public Partial Class StylesAndTemplatesCustomizingBoxesItemtemplate
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radautocompletebox-styles-and-templates-customizing-boxes-itemtemplate-creation_of_the_business_object-vb
        Public Class Country
            Public Property Name As String
            Public Property Capital As String
            Public Property Continent As Continent
            Public Property Flag As String
        End Class
        ' << radautocompletebox-styles-and-templates-customizing-boxes-itemtemplate-creation_of_the_business_object-vb

        Public Class Continent
            Public Property Name As String
            Public Property Code As String
        End Class
    End Class
End Namespace
