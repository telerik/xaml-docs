using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Input;
using Telerik.Windows.Controls.Map;
using System.Linq;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesZoomModes : Window
    {
        public FeaturesZoomModes()
        {
            this.InitializeComponent();
            // >> radmap-features-zoom-modes-block_9-cs
            this.map.MapZoomBar.RegisterSetZoomLevelCommand(zoomLevel, label, presetDataTemplate, new Uri(imagePath, UriKind.RelativeOrAbsolute));
            // << radmap-features-zoom-modes-block_9-cs
        }

        RadMap map = new RadMap();
        private int zoomLevel;
        private string label;
        private DataTemplate presetDataTemplate;
        private string imagePath;

        // >> radmap-features-zoom-modes-block_8-cs
        public void SubscribeInitializeCompleted()
        {
            InitializeComponent();
            this.map.InitializeCompleted += map_InitializeCompleted;
        }

        private void map_InitializeCompleted(object sender, EventArgs e)
        {
            this.SetCustomZoomLevelLabel(18, "My Level");
        }

        private void SetCustomZoomLevelLabel(int zoomLevel, string label)
        {
            CommandDescription description = (from cmd in this.map.MapZoomBar.Commands
                                              where (int)cmd.CommandParameter == zoomLevel
                                              select cmd).FirstOrDefault();
            if (description != null)
            {
                RoutedUICommand command = description.Command as RoutedUICommand;
                if (command != null)
                {
                    command.Text = label;
                }
            }
        }
        // << radmap-features-zoom-modes-block_8-cs



    }
}