Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Map
Imports System.Windows.Input
Imports System
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class HowToHowtoCustomizeCommands
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub



        ' >> radmap-how-to-howto-customize-commands-block_4-vb
        Private Const ImagePathFormat As String = "/Map;component/Silverlight/CustomCommands/Images/{0}.png"
        Private APIKey As String = "set-your-OSM-API-key-here"
        Private provider As OpenStreetMapProvider

        Public Sub CustomizeCommands()
            StyleManager.ApplicationTheme = New Windows11Theme()
            SetProvider()
        End Sub

        Private Sub SetProvider()
            provider = New OpenStreetMapProvider(APIKey) With {
                .StandardModeUserAgent = "My User Agent Text"
            }
            Me.radMap.Provider = provider

            Me.radMap.Provider.Commands.Clear()
            Dim commandDescription As CommandDescription = New CommandDescription() With {
    .Command = New DelegateCommand(AddressOf ExecuteCommand),
    .CommandParameter = "test",
    .DataTemplate = TryCast(Me.LayoutRoot.Resources("MyDataTemplate"), DataTemplate)
}

            Me.radMap.Provider.Commands.Add(commandDescription)
        End Sub

        Private Sub ExecuteCommand(parameter As Object)
            MessageBox.Show(String.Format("My command: {0}", parameter))
        End Sub

        ' << radmap-how-to-howto-customize-commands-block_4-vb
    End Class

    Friend Class Wrapper
        Private radMap As RadMap
        Private LayoutRoot As Grid
        ' >> radmap-how-to-howto-customize-commands-block_2-vb

        Private Const ImagePathFormat As String = "/Map;component/Silverlight/CustomCommands/Images/{0}.png"
        Private APIKey As String = "set-your-OSM-API-key-here"
        Private provider As OpenStreetMapProvider
        Private Sub SetProvider()
            provider = New OpenStreetMapProvider(APIKey) With {
                .StandardModeUserAgent = "My User Agent Text"
            }

            provider.Commands.Clear()
            AddCustomCommandAction(provider, "Restaurants")
            AddCustomCommandAction(provider, "Bars")
            AddCustomCommandAction(provider, "Museums")
            radMap.Provider = provider
        End Sub

        Private Sub AddCustomCommandAction(provider As OpenStreetMapProvider, poi As String)
            Dim commandText = String.Format("Find {0}", poi)
            Dim commandName = String.Format("Find{0}Command", poi)
            Dim commandDescription As CommandDescription = New CommandDescription()
            commandDescription.Command = New RoutedUICommand(commandText, commandName, GetType(OpenStreetMapProvider))
            commandDescription.CommandParameter = poi
            commandDescription.DataTemplate = TryCast(LayoutRoot.Resources("CustomCommandDataTemplate"), DataTemplate)
            Dim imagePath = String.Format(ImagePathFormat, poi)
            commandDescription.ImageUri = New Uri(imagePath, UriKind.RelativeOrAbsolute)
            Dim commandBinding As CommandBinding = New CommandBinding(commandDescription.Command, AddressOf ExecuteCustomCommand)
            provider.Commands.Add(commandDescription)
            provider.CommandBindingCollection.Add(commandBinding)
        End Sub

        Private Sub ExecuteCustomCommand(sender As Object, e As ExecutedRoutedEventArgs)
            ' execute custom action here...
        End Sub
        ' << radmap-how-to-howto-customize-commands-block_2-vb

    End Class
End Namespace


