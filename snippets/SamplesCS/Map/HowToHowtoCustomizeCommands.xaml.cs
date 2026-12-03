using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;
using System.Windows.Input;
using System;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.Map
{
    public partial class HowToHowtoCustomizeCommands : Window
    {
        public HowToHowtoCustomizeCommands()
        {
            this.InitializeComponent();
        }



        // >> radmap-how-to-howto-customize-commands-block_4-cs
        private const string ImagePathFormat = "/Map;component/Silverlight/CustomCommands/Images/{0}.png";
        private string APIKey = "set-your-OSM-API-key-here";
        private OpenStreetMapProvider provider;

        public void CustomizeCommands()
        {
            StyleManager.ApplicationTheme = new Windows11Theme();
            this.SetProvider();
        }

        private void SetProvider()
        {
            this.provider = new OpenStreetMapProvider(this.APIKey) { StandardModeUserAgent = "My User Agent Text" };
            this.radMap.Provider = this.provider;

            this.radMap.Provider.Commands.Clear();
            CommandDescription commandDescription = new CommandDescription()
            {
                Command = new DelegateCommand(this.ExecuteCommand),
                CommandParameter = "test",
                DataTemplate = this.LayoutRoot.Resources["MyDataTemplate"] as DataTemplate
            };

            this.radMap.Provider.Commands.Add(commandDescription);
        }

        private void ExecuteCommand(object parameter)
        {
            MessageBox.Show(string.Format("My command: {0}", parameter));
        }

        // << radmap-how-to-howto-customize-commands-block_4-cs
    }

    class Wrapper
    {
        RadMap radMap;
        Grid LayoutRoot;
        // >> radmap-how-to-howto-customize-commands-block_2-cs

        private const string ImagePathFormat = "/Map;component/Silverlight/CustomCommands/Images/{0}.png";
        private string APIKey = "set-your-OSM-API-key-here";
        private OpenStreetMapProvider provider;
        private void SetProvider()
        {
            this.provider = new OpenStreetMapProvider(this.APIKey) { StandardModeUserAgent = "My User Agent Text" };

            this.provider.Commands.Clear();
            this.AddCustomCommandAction(this.provider, "Restaurants");
            this.AddCustomCommandAction(this.provider, "Bars");
            this.AddCustomCommandAction(this.provider, "Museums");
            this.radMap.Provider = provider;
        }

        private void AddCustomCommandAction(OpenStreetMapProvider provider, string poi)
        {
            string commandText = string.Format("Find {0}", poi);
            string commandName = string.Format("Find{0}Command", poi);
            CommandDescription commandDescription = new CommandDescription();
            commandDescription.Command = new RoutedUICommand(commandText, commandName, typeof(OpenStreetMapProvider));
            commandDescription.CommandParameter = poi;
            commandDescription.DataTemplate = this.LayoutRoot.Resources["CustomCommandDataTemplate"] as DataTemplate;
            string imagePath = string.Format(ImagePathFormat, poi);
            commandDescription.ImageUri = new Uri(imagePath, UriKind.RelativeOrAbsolute);
            CommandBinding commandBinding = new CommandBinding(commandDescription.Command, ExecuteCustomCommand);
            provider.Commands.Add(commandDescription);
            provider.CommandBindingCollection.Add(commandBinding);
        }

        private void ExecuteCustomCommand(object sender, ExecutedRoutedEventArgs e)
        {
            // execute custom action here...
        }
        // << radmap-how-to-howto-customize-commands-block_2-cs

    }
}



