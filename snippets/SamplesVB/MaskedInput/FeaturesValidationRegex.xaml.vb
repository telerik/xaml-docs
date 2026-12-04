Imports Telerik.Windows.Controls
Imports System.ComponentModel.DataAnnotations
Imports System.Windows

Namespace WpfApplication.SamplesCS.MaskedInput
    Public Partial Class FeaturesValidationRegex
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmaskedinput-features-validation-regex-block_1-vb
        Public Class DataAnnotationAttributesValidationViewModel
            Inherits ViewModelBase
            Private doubleValueField As Double
            Private stringValueField As String
            Private decimalValueField As Decimal
            Private dateTimeValueField As Date
            <Range(-100R, 100R)>
            Public Property DoubleValue As Double
                Get
                    Return doubleValueField
                End Get
                Set(value As Double)
                    Call Validator.ValidateProperty(value, New ValidationContext(Me, Nothing, Nothing) With {
                        .MemberName = "DoubleValue"
                    })
                    doubleValueField = value
                    OnPropertyChanged("DoubleValue")
                End Set
            End Property
            <Range(GetType(Decimal), "-100", "100")>
            Public Property DecimalValue As Decimal
                Get
                    Return decimalValueField
                End Get
                Set(value As Decimal)
                    Call Validator.ValidateProperty(value, New ValidationContext(Me, Nothing, Nothing) With {
                        .MemberName = "DecimalValue"
                    })
                    decimalValueField = value
                    OnPropertyChanged("DecimalValue")
                End Set
            End Property
            <Range(GetType(Date), "01.01.1900", "01.01.2099")>
            Public Property DateTimeValue As Date
                Get
                    Return dateTimeValueField
                End Get
                Set(value As Date)
                    Call Validator.ValidateProperty(value, New ValidationContext(Me, Nothing, Nothing) With {
                        .MemberName = "DateTimeValue"
                    })
                    dateTimeValueField = value
                    OnPropertyChanged("DateTimeValue")
                End Set
            End Property
            <StringLength(6)>
            <Required()>
            Public Property StringValue As String
                Get
                    Return stringValueField
                End Get
                Set(value As String)
                    Call Validator.ValidateProperty(value, New ValidationContext(Me, Nothing, Nothing) With {
                        .MemberName = "StringValue"
                    })
                    stringValueField = value
                    OnPropertyChanged("StringValue")
                End Set
            End Property
        End Class
        ' << radmaskedinput-features-validation-regex-block_1-vb

        Private Sub Block3Method()
            ' >> radmaskedinput-features-validation-regex-block_3-vb
            DataContext = New DataAnnotationAttributesValidationViewModel()
            ' << radmaskedinput-features-validation-regex-block_3-vb
        End Sub

        ' >> radmaskedinput-features-validation-regex-block_4-vb
        Public Class MaskedInputViewModel
            Inherits ViewModelBase
            Private emailField As String = "username@email.com"
            ''' <summary>
            '''     Gets or sets the email.
            ''' </summary>
            <RegularExpression("\b[a-z0-9._%-]+@[a-z0-9.-]+\.[a-z]{2,4}\b", ErrorMessage:="Invalid Email Address.")>
            Public Property Email As String
                Get
                    Return emailField
                End Get
                Set(value As String)
                    If Not Equals(emailField, value) Then
                        Call Validator.ValidateProperty(value, New ValidationContext(Me, Nothing, Nothing) With {
                            .MemberName = "Email"
                        })
                        emailField = value
                        MyBase.OnPropertyChanged("Email")
                    End If
                End Set
            End Property
            Private webAddressField As String = "http://www.sampleaddress.com"
            ''' <summary>
            '''     Gets or sets the webAddress.
            ''' </summary>
            <RegularExpression("http://www.+\b[a-z0-9._%-]+\.[a-z]{2,4}\b", ErrorMessage:="Invalid Web Address.")>
            Public Property WebAddress As String
                Get
                    Return webAddressField
                End Get
                Set(value As String)
                    If Not Equals(webAddressField, value) Then
                        Call Validator.ValidateProperty(value, New ValidationContext(Me, Nothing, Nothing) With {
                            .MemberName = "WebAddress"
                        })
                        webAddressField = value
                        MyBase.OnPropertyChanged("WebAddress")
                    End If
                End Set
            End Property
        End Class
        ' << radmaskedinput-features-validation-regex-block_4-vb

    End Class
End Namespace

Namespace MaskedInputValidation
    Public Class MaskedInputViewModel
        Public Property Email As String
        Public Property WebAddress As String
    End Class
End Namespace
