Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView
Imports System.Resources

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class Localization
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ConfigureLocalization()
            ' >> radscheduleview-localization-block_2-vb
            LocalizationManager.Manager = New CustomLocalizationManager()
            ' << radscheduleview-localization-block_2-vb

            ' >> radscheduleview-localization-block_4-vb
            LocalizationManager.Manager = New LocalizationManager() With {
    .ResourceManager = ScheduleViewResources.ResourceManager
}
            ' << radscheduleview-localization-block_4-vb
        End Sub

        ' >> radscheduleview-localization-block_6-vb
        Public Class CustomLocalizationManager
            Inherits ScheduleViewLocalizationManager
            Public Overrides Function GetStringOverride(key As String) As String
                Select Case key
                    Case "Timeline"
                        Return "Zeitline"
                    Case "Day"
                        Return "Tag"
                    Case "Week"
                        Return "Woche"
                    Case "Month"
                        Return "Monat"
                    Case "SaveAndCloseCommandText"
                        Return "Speichern & Sliessen"
                    Case "EditRecurrence"
                        Return "Serie bearbeithen"
                    Case "Categories"
                        Return "Kategrisieren"
                End Select
                Return MyBase.GetStringOverride(key)
            End Function
        End Class
        ' << radscheduleview-localization-block_6-vb

        Public Class AnotherCustomLocalizationManager
            Inherits ScheduleViewLocalizationManager
            ' >> radscheduleview-localization-block_8-vb
            Public Overrides Function GetStringOverride(key As String) As String
                Select Case key
                    '----------------------
                    Case "Timeline"
                        Return ScheduleViewResources.Timeline
                        '----------------------
                End Select
                Return MyBase.GetStringOverride(key)
            End Function
            ' << radscheduleview-localization-block_8-vb
        End Class

        ' >> radscheduleview-localization-block_9-vb
        Public Partial Class App
            Inherits Application
            Public Sub New()
                System.Threading.Thread.CurrentThread.CurrentCulture = New CultureInfo("nl")
                System.Threading.Thread.CurrentThread.CurrentUICulture = New CultureInfo("nl")
            End Sub
        End Class
        ' << radscheduleview-localization-block_9-vb

    End Class
    Friend Class ScheduleViewResources
        Private Shared _ResourceManager As System.Resources.ResourceManager, _Timeline As String

        Public Shared Property ResourceManager As ResourceManager
            Get
                Return _ResourceManager
            End Get
            Friend Set(value As ResourceManager)
                _ResourceManager = value
            End Set
        End Property

        Public Shared Property Timeline As String
            Get
                Return _Timeline
            End Get
            Friend Set(value As String)
                _Timeline = value
            End Set
        End Property
    End Class
End Namespace
