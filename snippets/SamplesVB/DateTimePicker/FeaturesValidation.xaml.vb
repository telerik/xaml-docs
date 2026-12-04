Imports Telerik.Windows.Controls
Imports System
Imports System.ComponentModel
Imports System.Windows

Namespace WpfApplication.SamplesCS.DateTimePicker
    Public Partial Class FeaturesValidation
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddatetimepicker-features-validation-example_1_view_model_with_validation_logic_implementation-vb
        Public Class ValidationViewModel
            Inherits ViewModelBase
            Implements IDataErrorInfo
            Private dateField As Date
            Public Property [Date] As Date
                Get
                    Return dateField
                End Get
                Set(value As Date)
                    If dateField <> value Then
                        dateField = value
                        OnPropertyChanged("Date")
                    End If
                End Set
            End Property

            Public ReadOnly Property [Error] As String Implements IDataErrorInfo.Error
                Get
                    Return Nothing
                End Get
            End Property

            Default Public ReadOnly Property Item(columnName As String) As String Implements IDataErrorInfo.Item
                Get
                    If Equals(columnName, NameOf(ValidationViewModel.Date)) Then
                        Return ValidateDate()
                    End If
                    Return Nothing
                End Get
            End Property

            Private Function ValidateDate() As String
                If dateField.DayOfWeek = DayOfWeek.Saturday OrElse dateField.DayOfWeek = DayOfWeek.Sunday Then
                    Return "This date is in the weekend. Please choose a weekday."
                End If
                Return Nothing
            End Function
        End Class
        ' << raddatetimepicker-features-validation-example_1_view_model_with_validation_logic_implementation-vb

        Private Class MainWindow
            Inherits Window
            Private Sub InitializeComponent()
            End Sub

            ' >> raddatetimepicker-features-validation-example_3_setting_the_view_model-vb
            Public Sub New()
                InitializeComponent()
                DataContext = New ValidationViewModel() With {
                    .[Date] = Date.Now
                }
            End Sub
            ' << raddatetimepicker-features-validation-example_3_setting_the_view_model-vb
        End Class
    End Class
End Namespace
