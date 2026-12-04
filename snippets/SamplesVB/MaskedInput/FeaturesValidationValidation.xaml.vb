Imports Telerik.Windows.Controls
Imports System.ComponentModel.DataAnnotations
Imports System.Windows

Namespace WpfApplication.SamplesCS.MaskedInput
    Public Partial Class FeaturesValidationValidation
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmaskedinput-features-validation-validation-block_1-vb
        Public Class DataValidationViewModel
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
                    stringValueField = value
                    OnPropertyChanged("StringValue")
                End Set
            End Property
        End Class
        ' << radmaskedinput-features-validation-validation-block_1-vb

        Private Sub Block3Method()
            ' >> radmaskedinput-features-validation-validation-block_3-vb
            DataContext = New DataValidationViewModel()
            ' << radmaskedinput-features-validation-validation-block_3-vb
        End Sub

    End Class
End Namespace
