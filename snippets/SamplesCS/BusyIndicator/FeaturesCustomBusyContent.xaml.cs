using Telerik.Windows.Controls;
using System;
using System.Windows;

namespace WpfApplication.SamplesCS.BusyIndicator
{
    public partial class FeaturesCustomBusyContent : Window
    {
        public FeaturesCustomBusyContent()
        {
            this.InitializeComponent();
        }

        private void showIndicatorButton_Click(object sender, RoutedEventArgs e)
        {

        }
        /*
       // >> radbusyindicator-features-custom-busy-content-busycontenttemplatesample_class_implementation-cs
           public partial class BusyContentTemplateSample : UserControl, INotifyPropertyChanged
           {
               private int progressValue;
               private DispatcherTimer progressTimer;
               public event PropertyChangedEventHandler PropertyChanged;
               public BusyContentTemplateSample()
               {
                   InitializeComponent();
                   this.DataContext = this;

                   this.progressTimer = new DispatcherTimer();
                   this.progressTimer.Interval = TimeSpan.FromSeconds( 1 );
                   this.progressTimer.Tick += new EventHandler( this.progressTimer_Tick );
               }
               public int ProgressValue
               {
                   get
                   {
                       return this.progressValue;
                   }
                   set
                   {
                       if ( this.progressValue == value )
                           return;
                       this.progressValue = value;
                       if ( this.PropertyChanged != null )
                           this.PropertyChanged( this, new PropertyChangedEventArgs( "ProgressValue" ) );
                   }
               }
               private void showIndicatorButton_Click( object sender, RoutedEventArgs e )
               {
                   this.progressTimer.Start();
                   this.ProgressValue = 100;
                   this.radBusyIndicator.IsBusy = true;
               }
               private void progressTimer_Tick( object sender, EventArgs e )
               {
                   this.ProgressValue--;
                   if ( this.ProgressValue == 0 )
                   {
                       this.progressTimer.Stop();
                       this.radBusyIndicator.IsBusy = false;
                   }
               }
           }
       // << radbusyindicator-features-custom-busy-content-busycontenttemplatesample_class_implementation-cs

       */
    }
}