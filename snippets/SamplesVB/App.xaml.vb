Imports System
Imports System.Windows

<Assembly: System.Runtime.Versioning.SupportedOSPlatform("windows7.0")>

Namespace SamplesCS
    ''' <summary>
    ''' Interaction logic for App.xaml
    ''' </summary>
    Public Partial Class App
        Inherits Application
        Protected Overrides Sub OnStartup(e As StartupEventArgs)
            Const themePath = "/Telerik.Windows.Themes.Fluent;component/Themes/"
#If NETFRAMEWORK Then
            Resources.MergedDictionaries.Add(New ResourceDictionary With {.Source = New Uri(themePath & "Telerik.Windows.Controls.RichTextBoxUI.xaml", UriKind.Relative)})
            Resources.MergedDictionaries.Add(New ResourceDictionary With {.Source = New Uri(themePath & "Telerik.Windows.Documents.Proofing.xaml", UriKind.Relative)})
            Resources.MergedDictionaries.Add(New ResourceDictionary With {.Source = New Uri(themePath & "Telerik.Windows.Documents.xaml", UriKind.Relative)})
#Else
            Resources.MergedDictionaries.Add(New ResourceDictionary With {
                .Source = New Uri(themePath & "Telerik.Windows.Controls.RichTextBox.xaml", UriKind.Relative)
            })
#End If
            MyBase.OnStartup(e)
        End Sub
    End Class
End Namespace
