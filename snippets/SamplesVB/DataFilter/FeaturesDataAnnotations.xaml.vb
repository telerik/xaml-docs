Imports System.Windows
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Namespace WpfApplication.SamplesCS.DataFilter
    Public Partial Class FeaturesDataAnnotations
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddatafilter-features-data-annotations-defining_class_person-vb
        Public Class Person
            <Display(AutoGenerateFilter:=False)>
            Public Property Name As String
            <Display(ShortName:="Company's Name")>
            Public Property CompanyName As String
            Public Property Title As String
        End Class
        ' << raddatafilter-features-data-annotations-defining_class_person-vb

        ' >> raddatafilter-features-data-annotations-setting_a_property_to_not_be_displayed-vb
        <Browsable(False)>
        <Display(ShortName:="Company's Address")>
        Public Property CompanyAddress As String
        ' << raddatafilter-features-data-annotations-setting_a_property_to_not_be_displayed-vb
    End Class
End Namespace
