using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Callout
{
    public partial class FeaturesPopupusageEvents : Window
    {
        public FeaturesPopupusageEvents()
        {
            this.InitializeComponent();
        }



        // >> radcallout-features-popupusage-events-example_1_add_event_handler_to_popupopening_in_xaml-cs
        void SubscribeToPopupOpening()
        {
            CalloutPopupService.AddPopupOpeningHandler(myPlacementTargetElement, OnPopupOpening);
        }

        private void OnPopupOpening(object sender, CancelRoutedEventArgs e)
        {
        }
        // << radcallout-features-popupusage-events-example_1_add_event_handler_to_popupopening_in_xaml-cs

        // >> radcallout-features-popupusage-events-example_1_add_event_handler_to_popupopening_in_xaml-cs
        public void SubscribeToPopupOpened()
        {
            CalloutPopupService.AddPopupOpenedHandler(myPlacementTargetElement, OnPopupOpened);
        }
        private void OnPopupOpened(object sender, RoutedEventArgs e)
        {
        }
        // << radcallout-features-popupusage-events-example_1_add_event_handler_to_popupopening_in_xaml-cs

        // >> radcallout-features-popupusage-events-example_1_add_event_handler_to_popupopening_in_xaml-cs
        public void SubscribeToPopupClosing()
        {
            CalloutPopupService.AddPopupClosingHandler(myPlacementTargetElement, OnPopupClosing);
        }
        private void OnPopupClosing(object sender, CancelRoutedEventArgs e)
        {
        }
        // << radcallout-features-popupusage-events-example_1_add_event_handler_to_popupopening_in_xaml-cs

        // >> radcallout-features-popupusage-events-example_1_add_event_handler_to_popupopening_in_xaml-cs
        public void SubscribeToPopupClosed()
        {
            CalloutPopupService.AddPopupClosedHandler(myPlacementTargetElement, OnPopupClosed);
        }
        private void OnPopupClosed(object sender, RoutedEventArgs e)
        {
        }
        // << radcallout-features-popupusage-events-example_1_add_event_handler_to_popupopening_in_xaml-cs

        // >> radcallout-features-popupusage-events-example_6_remove_event_handlers-cs
        public void RemoveSubscriptionToAllEvents()
        {
            CalloutPopupService.RemovePopupOpeningHandler(myPlacementTargetElement, OnPopupOpening);
            CalloutPopupService.RemovePopupOpenedHandler(myPlacementTargetElement, OnPopupOpened);
            CalloutPopupService.RemovePopupClosingHandler(myPlacementTargetElement, OnPopupClosing);
            CalloutPopupService.RemovePopupClosedHandler(myPlacementTargetElement, OnPopupClosed);
        }

        // << radcallout-features-popupusage-events-example_6_remove_event_handlers-cs
    }
}