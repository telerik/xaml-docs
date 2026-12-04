Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class ItemsManipulationRaddiagramsFeaturesEdit
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-items-manipulation-raddiagrams-features-edit-block_4-vb
            Me.shape.DataContext = New DataItem() With {
                .IpAddress = "5.5.5.5"
            }
            ' << raddiagram-items-manipulation-raddiagrams-features-edit-block_4-vb
        End Sub

        ' >> raddiagram-items-manipulation-raddiagrams-features-edit-block_3-vb
        Public Class DataItem
            Inherits ViewModelBase
            Private ipAddressField As String
            Public Property IpAddress As String
                Get
                    Return ipAddressField
                End Get
                Set(value As String)
                    ipAddressField = value
                    OnPropertyChanged("IpAddress")
                End Set
            End Property
        End Class
        ' << raddiagram-items-manipulation-raddiagrams-features-edit-block_3-vb


    End Class
End Namespace
