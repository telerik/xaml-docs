Imports System
Imports System.Globalization
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Markup

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class TroubleshootingApplyCurrentculture
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    Public Class MainWindow
        Inherits Window
        ' >> radgridview-troubleshooting-apply-currentculture-solution-vb
        Public Sub New()
            InitializeComponent()
            Language = XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)
        End Sub
        ' << radgridview-troubleshooting-apply-currentculture-solution-vb

        Public Sub InitializeComponent()
        End Sub
    End Class

    Public Class MainPage
        Inherits Page
        ' >> radgridview-troubleshooting-apply-currentculture-solution-vb
        Public Sub New()
            InitializeComponent()
            Dispatcher.BeginInvoke(New Action(Sub() Language = XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.Name)))
        End Sub
        ' << radgridview-troubleshooting-apply-currentculture-solution-vb

        Public Sub InitializeComponent()
        End Sub
    End Class
End Namespace
