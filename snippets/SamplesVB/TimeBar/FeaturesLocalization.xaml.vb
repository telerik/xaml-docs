Imports System.Globalization
Imports System.Resources
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.TimeBar
    Public Partial Class FeaturesLocalization
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radtimebar-features-localization-block_8-vb
            LocalizationManager.Manager = New CustomLocalizationManager()
            ' << radtimebar-features-localization-block_8-vb

            ' >> radtimebar-features-localization-block_2-vb
            LocalizationManager.Manager = New LocalizationManager() With {
    .ResourceManager = RadTimeBarResource.ResourceManager
}
            ' << radtimebar-features-localization-block_2-vb

            ' >> radtimebar-features-localization-block_4-vb
            Dim culture As CultureInfo = New CultureInfo("de")
            System.Threading.Thread.CurrentThread.CurrentCulture = culture
            System.Threading.Thread.CurrentThread.CurrentUICulture = culture
            ' << radtimebar-features-localization-block_4-vb
        End Sub





        ' >> radtimebar-features-localization-block_6-vb
        Public Class CustomLocalizationManager
            Inherits LocalizationManager
            Public Overrides Function GetStringOverride(key As String) As String
                Select Case key
                    Case "Day"
                        Return "Tag"
                    Case "Week"
                        Return "Woche"
                    Case "Month"
                        Return "Monat"
                    Case "Quarter"
                        Return "Quartal"
                End Select
                Return MyBase.GetStringOverride(key)
            End Function
        End Class
        ' << radtimebar-features-localization-block_6-vb



        ' >> radtimebar-features-localization-block_10-vb
        Public Sub App()
            System.Threading.Thread.CurrentThread.CurrentCulture = New CultureInfo("de")
            System.Threading.Thread.CurrentThread.CurrentUICulture = New CultureInfo("de")
            Me.InitializeComponent()
        End Sub
        ' << radtimebar-features-localization-block_10-vb

    End Class

    Public Class RadTimeBarResource
        Private Shared _ResourceManager As System.Resources.ResourceManager

        Public Shared Property ResourceManager As ResourceManager
            Get
                Return _ResourceManager
            End Get
            Friend Set(value As ResourceManager)
                _ResourceManager = value
            End Set
        End Property
    End Class
End Namespace
