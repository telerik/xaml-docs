Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Buttons
    Public Partial Class FeaturesDropdownButton
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radbuttons-features-dropdown-button-block_2-vb
        Private radDropDownButton As RadDropDownButton = New RadDropDownButton() With {
            .Content = "Click Me!"
        }
        ' << radbuttons-features-dropdown-button-block_2-vb
    End Class
End Namespace
