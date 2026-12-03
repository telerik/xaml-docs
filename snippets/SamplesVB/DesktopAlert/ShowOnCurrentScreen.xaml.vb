Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.DesktopAlert
    Public Partial Class ShowOnCurrentScreen
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub AttachToMainWindow()
            ' >> raddesktopalert-show-on-current-screen-attach_the_raddesktopalertmanager_to_the_mainwindow-vb
            Dim manager = New RadDesktopAlertManager()
            manager.Attach(Global.SamplesCS.App.Current.MainWindow)
            ' << raddesktopalert-show-on-current-screen-attach_the_raddesktopalertmanager_to_the_mainwindow-vb
        End Sub

        Private Sub AttachToDependencyObject()
            ' >> raddesktopalert-show-on-current-screen-attach_the_raddesktopalertmanager_to_a_dependencyobject-vb
            Dim manager = New RadDesktopAlertManager()
            manager.Attach(Me.LayoutRoot)
            ' << raddesktopalert-show-on-current-screen-attach_the_raddesktopalertmanager_to_a_dependencyobject-vb

            ' >> raddesktopalert-show-on-current-screen-detach_the_raddesktopalertmanager-vb
            manager.Detach()
            ' << raddesktopalert-show-on-current-screen-detach_the_raddesktopalertmanager-vb
        End Sub
    End Class
End Namespace
