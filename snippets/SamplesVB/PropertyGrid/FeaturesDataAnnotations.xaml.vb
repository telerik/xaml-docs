Imports System.Windows
Imports System
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class FeaturesDataAnnotations
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpropertygrid-features-data-annotations-block_3-vb
            Me.propertyGrid1.Item = New Employee() With {
    .FirstName = "Sarah",
    .LastName = "Blake",
    .PhoneNum = "(555) 943-231",
    .Occupation = "Supplies Manager",
    .Salary = 3500,
    .StartingDate = New DateTime(2005, 12, 4)
}
            ' << radpropertygrid-features-data-annotations-block_3-vb
        End Sub

        ' >> radpropertygrid-features-data-annotations-block_1-vb
        Public Class Employee
            Public Property FirstName As String
            Public Property LastName As String
            Public Property PhoneNum As String
            Public Property Salary As Integer
            Public Property Occupation As String
            Public Property StartingDate As Date
        End Class
        ' << radpropertygrid-features-data-annotations-block_1-vb



        ' >> radpropertygrid-features-data-annotations-block_4-vb
        'Rename the StartingDate property to Year in the UI
        <Display(Name:="Year")>
        Public Property StartingDate As Date
        'Set a description to the FirstName property and categorize it to be from the group "Personal Information"
        <Display(Description:="Employee's first name.", GroupName:="Personal Information")>
        Public Property FirstName As String
        'Set a description to the LastName property and categorize it to be from the group "Personal Information"
        <Display(Description:="Employee's last name.", GroupName:="Personal Information")>
        Public Property LastName As String
        ' << radpropertygrid-features-data-annotations-block_4-vb



    End Class
    Friend Class Wrapper3
        ' >> radpropertygrid-features-data-annotations-block_6-vb
        'Set StartingDate as Read-Only
        <[ReadOnly](True)>
        Public Property StartingDate As Date
        ' << radpropertygrid-features-data-annotations-block_6-vb
    End Class
    Friend Class Wrapper2
        ' >> radpropertygrid-features-data-annotations-block_5-vb
        'Hide StartingDate from the UI
        <Browsable(False)>
        Public Property StartingDate As Date
        ' << radpropertygrid-features-data-annotations-block_5-vb


    End Class

    Friend Class WrapperClass
        ' >> radpropertygrid-features-data-annotations-block_7-vb
        <Display(Description:="Employee's first name.", GroupName:="Personal Information")>
        Public Property FirstName As String
        <Display(Description:="Employee's last name.", GroupName:="Personal Information")>
        Public Property LastName As String
        <Display(Name:="Occupation", GroupName:="Job Description")>
        Public Property Occupation As String
        <Browsable(False)>
        Public Property Salary As Integer
        <Display(Name:="Number", GroupName:="Job Description")>
        Public Property PhoneNum As String
        <[ReadOnly](True)>
        Public Property StartingDate As Date
        ' << radpropertygrid-features-data-annotations-block_7-vb }



    End Class
End Namespace
