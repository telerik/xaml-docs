Imports System
Imports System.Collections.Generic
Imports System.ComponentModel.DataAnnotations
Imports System.Text.RegularExpressions
Imports System.Windows
Imports System.Windows.Data
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Diagrams.Core

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class FeaturesValidation
        Inherits System.Windows.Window
        Private _IntProp As Integer, _StringProp As String, _DateTimeProp As System.DateTime
        Private rpg As Telerik.Windows.Controls.RadPropertyGrid

        Public Property IntProp As Integer
            Get
                Return _IntProp
            End Get
            Private Set(value As Integer)
                _IntProp = value
            End Set
        End Property

        Public Property StringProp As String
            Get
                Return _StringProp
            End Get
            Private Set(value As String)
                _StringProp = value
            End Set
        End Property

        Public Property DateTimeProp As System.DateTime
            Get
                Return _DateTimeProp
            End Get
            Private Set(value As System.DateTime)
                _DateTimeProp = value
            End Set
        End Property
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpropertygrid-features-validation-block_8-vb
            Me.rpg.PropertySetsValidationFunction = New System.Func(Of String, Object, String)(Function(s, t)
                                                                                                   If Equals(s, "Name") AndAlso t IsNot Nothing AndAlso t.ToString().Length < 5 Then
                                                                                                       Return "Name should contain more than 5 characters!"
                                                                                                   Else
                                                                                                       Return Nothing
                                                                                                   End If
                                                                                               End Function)
            ' << radpropertygrid-features-validation-block_8-vb
        End Sub

        ' >> radpropertygrid-features-validation-block_1-vb
        Private Sub rpg_AutoGeneratingPropertyDefinition(sender As Object, e As Telerik.Windows.Controls.Data.PropertyGrid.AutoGeneratingPropertyDefinitionEventArgs)
            TryCast(e.PropertyDefinition.Binding, System.Windows.Data.Binding).ValidatesOnDataErrors = True
            TryCast(e.PropertyDefinition.Binding, System.Windows.Data.Binding).NotifyOnValidationError = True
        End Sub
        ' << radpropertygrid-features-validation-block_1-vb

        ' >> radpropertygrid-features-validation-block_2-vb
        Default Public ReadOnly Property Item(columnName As String) As String
            Get
                If Equals(columnName, "IntProp") Then
                    Return If(Me.IntProp < 100 AndAlso Me.IntProp > 0, String.Empty, "Value should be in the range of (0, 100)")
                End If
                If Equals(columnName, "StringProp") Then
                    Return If(Not Equals(Me.StringProp, Nothing) AndAlso System.Text.RegularExpressions.Regex.IsMatch(Me.StringProp, "^[0-9]+[\p{L}]*"), String.Empty, "Value should math the regex: ^[0-9]+[\p{L}]*")
                End If
                If Equals(columnName, "DateTimeProp") Then
                    Return If(Me.DateTimeProp.Year > 1900, String.Empty, "Date should be after 1/1/1900")
                End If
                Return String.Empty
            End Get
        End Property
        ' << radpropertygrid-features-validation-block_2-vb

        ' >> radpropertygrid-features-validation-block_3-vb
        Private Sub ValidateName()
            Dim [error] = "Name must be at least 5 characters!"

            If Equals(Me.Name, Nothing) OrElse Me.Name.Length < 5 Then
                Me.AddError("Name", [error])
            Else
                Me.RemoveError("Name", [error])
            End If
        End Sub
        ' << radpropertygrid-features-validation-block_3-vb
        Private nameField As String
        ' >> radpropertygrid-features-validation-block_4-vb
        Public Property Name As String
            Get
                Return Me.nameField
            End Get
            Set(value As String)
                If Not Equals(value, Me.nameField) OrElse Equals(value, Nothing) Then
                    Me.nameField = value
                    Me.OnPropertyChanged("Name")
                    Me.ValidateName()
                End If
            End Set
        End Property
        ' << radpropertygrid-features-validation-block_4-vb

        ' >> radpropertygrid-features-validation-block_5-vb
        Private Sub rpg1_AutoGeneratingPropertyDefinition(sender As Object, e As Telerik.Windows.Controls.Data.PropertyGrid.AutoGeneratingPropertyDefinitionEventArgs)
            TryCast(e.PropertyDefinition.Binding, System.Windows.Data.Binding).ValidatesOnExceptions = True
        End Sub
        ' << radpropertygrid-features-validation-block_5-vb

        ' >> radpropertygrid-features-validation-block_6-vb
        Private requiredFieldField As String
        <System.ComponentModel.DataAnnotations.RequiredAttribute(ErrorMessage:="This field is Required.")>
        Public Property RequiredField As String
            Get
                Return Me.requiredFieldField
            End Get
            Set(value As String)
                Me.requiredFieldField = value
                Me.ValidateProperty("RequiredField", value)
                Me.OnPropertyChanged("RequiredField")
            End Set
        End Property
        ' << radpropertygrid-features-validation-block_6-vb

        ' >> radpropertygrid-features-validation-block_7-vb
        Public Sub ValidateProperty(propName As String, value As Object)
            Dim result = New System.Collections.Generic.List(Of System.ComponentModel.DataAnnotations.ValidationResult)()
            Call System.ComponentModel.DataAnnotations.Validator.TryValidateProperty(value, New System.ComponentModel.DataAnnotations.ValidationContext(Me, Nothing, Nothing) With {
                .MemberName = propName
            }, result)
            If result.Count > 0 Then
                Throw New System.ComponentModel.DataAnnotations.ValidationException(result(CInt((0))).ErrorMessage)
            End If
        End Sub
        ' << radpropertygrid-features-validation-block_7-vb


        Private Sub OnPropertyChanged(name As String)

        End Sub


        Private Sub RemoveError(v As String, [error] As String)
            Throw New System.NotImplementedException()
        End Sub

        Private Sub AddError(v As String, [error] As String)
            Throw New System.NotImplementedException()
        End Sub
    End Class
End Namespace
