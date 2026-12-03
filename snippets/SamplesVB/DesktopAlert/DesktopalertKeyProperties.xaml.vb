Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.DesktopAlert
    Public Partial Class DesktopalertKeyProperties
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

        End Sub

        Private Sub OnCommandExecuted(parameter As Object)
        End Sub

        Private Sub Example1()
            ' >> raddesktopalert-desktopalert-key-properties-example_1_setting_header-vb
            Dim alert = New RadDesktopAlert()
            alert.Header = "Mail Notification"
            ' << raddesktopalert-desktopalert-key-properties-example_1_setting_header-vb
        End Sub

        Private Sub Example2()
            ' >> raddesktopalert-desktopalert-key-properties-example_2_setting_content-vb
            Dim alert = New RadDesktopAlert()
            alert.Content = "Hello, Here are two things that we noticed today on our front-end meeting"
            ' << raddesktopalert-desktopalert-key-properties-example_2_setting_content-vb
        End Sub

        Private Sub Example3()
            ' >> raddesktopalert-desktopalert-key-properties-example_3_setting_showduration-vb
            Dim alert = New RadDesktopAlert()
            alert.ShowDuration = 3000
            ' << raddesktopalert-desktopalert-key-properties-example_3_setting_showduration-vb
        End Sub

        Private Sub Example4()
            ' >> raddesktopalert-desktopalert-key-properties-example_4_setting_icon-vb
            Dim alert = New RadDesktopAlert()
            ' the "DesktopAlertIcon" in the example below points to a Telerik's ImageSource resource defined in the XAML, similar to this: <ImageSource x:Key="DesktopAlertIcon">pack://application:,,,/Telerik.Windows.Controls.Navigation;component/Themes/Images/DesktopAlertIconFlatBlack.png</ImageSource>
            Dim icon As ImageSource = TryCast(Application.Current.FindResource("DesktopAlertIcon"), ImageSource)
            alert.Icon = New Image With {
                .Source = icon,
                .Width = 48,
                .Height = 48
            }
            ' << raddesktopalert-desktopalert-key-properties-example_4_setting_icon-vb
        End Sub

        Private Sub Example5()
            ' >> raddesktopalert-desktopalert-key-properties-example_5_setting_iconcolumnwidth-vb
            Dim alert = New RadDesktopAlert()
            alert.IconColumnWidth = 75
            ' << raddesktopalert-desktopalert-key-properties-example_5_setting_iconcolumnwidth-vb
        End Sub

        Private Sub Example6()
            ' >> raddesktopalert-desktopalert-key-properties-example_6_setting_iconmargin-vb
            Dim alert = New RadDesktopAlert()
            alert.IconMargin = New Thickness(0, 0, 10, 10)
            ' << raddesktopalert-desktopalert-key-properties-example_6_setting_iconmargin-vb
        End Sub

        Private Sub Example7()
            ' >> raddesktopalert-desktopalert-key-properties-example_7_setting_command-vb
            Dim alert = New RadDesktopAlert()
            alert.Command = New DelegateCommand(AddressOf OnCommandExecuted)
            ' << raddesktopalert-desktopalert-key-properties-example_7_setting_command-vb
        End Sub

        Private Sub Example8()
            ' >> raddesktopalert-desktopalert-key-properties-example_8_setting_canautoclose-vb
            Dim alert = New RadDesktopAlert()
            alert.CanAutoClose = True
            ' << raddesktopalert-desktopalert-key-properties-example_8_setting_canautoclose-vb
        End Sub

        Private Sub Example9()
            ' >> raddesktopalert-desktopalert-key-properties-example_9_setting_canautoclose_using_desktopalertparameters-vb
            Dim manager = New RadDesktopAlertManager()
            manager.ShowAlert(New DesktopAlertParameters With {
    .CanAutoClose = False,
    .Header = "Message",
    .Content = "A new message has arrived!"
})
            ' << raddesktopalert-desktopalert-key-properties-example_9_setting_canautoclose_using_desktopalertparameters-vb
        End Sub

        Private Sub Example10()
            ' >> raddesktopalert-desktopalert-key-properties-example_10_setting_showclosebutton-vb
            Dim alert = New RadDesktopAlert()
            alert.ShowCloseButton = False
            ' << raddesktopalert-desktopalert-key-properties-example_10_setting_showclosebutton-vb
        End Sub

        Private Sub Example11()
            ' >> raddesktopalert-desktopalert-key-properties-example_11_setting_showmenubutton-vb
            Dim alert = New RadDesktopAlert()
            alert.ShowMenuButton = False
            ' << raddesktopalert-desktopalert-key-properties-example_11_setting_showmenubutton-vb
        End Sub

        Private Sub Example12()
            ' >> raddesktopalert-desktopalert-key-properties-example_12_setting_showintaskswitcher-vb
            Dim alert = New RadDesktopAlert()
            alert.ShowInTaskSwitcher = False
            ' << raddesktopalert-desktopalert-key-properties-example_12_setting_showintaskswitcher-vb
        End Sub
    End Class
End Namespace
