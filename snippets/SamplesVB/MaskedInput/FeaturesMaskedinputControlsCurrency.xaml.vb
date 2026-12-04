Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.MaskedInput
    Public Partial Class FeaturesMaskedinputControlsCurrency
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        ' >> radmaskedinput-features-maskedinput-controls-currency-block_2-xaml
        Public Class ViewModel
            Inherits ViewModelBase
            Private amountField As Decimal?

            Public Sub New()
                Amount = 12345.67D
            End Sub

            Public Property Amount As Decimal?
                Get
                    Return amountField
                End Get
                Set(value As Decimal?)
                    If amountField <> value Then
                        amountField = value
                        OnPropertyChanged("Amount")
                    End If
                End Set
            End Property
        End Class
        ' << radmaskedinput-features-maskedinput-controls-currency-block_2-xaml
    End Class
End Namespace
