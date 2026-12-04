Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.SpellChecker
    Public Partial Class FeaturesWindowSettings
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radspellchecker-features-window-settings-block_1-vb
        Public Partial Class MainWindow
            Inherits Window
            Shared Sub New()
                RadSpellChecker.WindowSettings.IsAddToDictionaryButtonVisible = False
                RadSpellChecker.WindowSettings.IsIgnoreAllButtonVisible = False
                RadSpellChecker.WindowSettings.IsEditCustomDictionaryButtonVisible = False
            End Sub

            Public Sub New()
                InitializeComponent()
            End Sub

            Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
                RadSpellChecker.Check(textBox, SpellCheckingMode.AllAtOnce)
            End Sub
        End Class
        ' << radspellchecker-features-window-settings-block_1-vb

        Public Partial Class MainWindow
            Private textBox As TextBox = New TextBox()
            Private Sub InitializeComponent()
            End Sub
        End Class

    End Class
End Namespace
