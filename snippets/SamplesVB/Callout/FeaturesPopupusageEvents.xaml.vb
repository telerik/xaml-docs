Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Callout
    Public Partial Class FeaturesPopupusageEvents
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub



        ' >> radcallout-features-popupusage-events-example_1_add_event_handler_to_popupopening_in_xaml-vb
        Private Sub SubscribeToPopupOpening()
            Call CalloutPopupService.AddPopupOpeningHandler(Me.myPlacementTargetElement, New CalloutPopupOpeningEventHandler(AddressOf OnPopupOpening))
        End Sub

        Private Sub OnPopupOpening(sender As Object, e As CancelRoutedEventArgs)
        End Sub
        ' << radcallout-features-popupusage-events-example_1_add_event_handler_to_popupopening_in_xaml-vb

        ' >> radcallout-features-popupusage-events-example_1_add_event_handler_to_popupopening_in_xaml-vb
        Public Sub SubscribeToPopupOpened()
            Call CalloutPopupService.AddPopupOpenedHandler(Me.myPlacementTargetElement, New RoutedEventHandler(AddressOf OnPopupOpened))
        End Sub
        Private Sub OnPopupOpened(sender As Object, e As RoutedEventArgs)
        End Sub
        ' << radcallout-features-popupusage-events-example_1_add_event_handler_to_popupopening_in_xaml-vb

        ' >> radcallout-features-popupusage-events-example_1_add_event_handler_to_popupopening_in_xaml-vb
        Public Sub SubscribeToPopupClosing()
            Call CalloutPopupService.AddPopupClosingHandler(Me.myPlacementTargetElement, New CalloutPopupClosingEventHandler(AddressOf OnPopupClosing))
        End Sub
        Private Sub OnPopupClosing(sender As Object, e As CancelRoutedEventArgs)
        End Sub
        ' << radcallout-features-popupusage-events-example_1_add_event_handler_to_popupopening_in_xaml-vb

        ' >> radcallout-features-popupusage-events-example_1_add_event_handler_to_popupopening_in_xaml-vb
        Public Sub SubscribeToPopupClosed()
            Call CalloutPopupService.AddPopupClosedHandler(Me.myPlacementTargetElement, New RoutedEventHandler(AddressOf OnPopupClosed))
        End Sub
        Private Sub OnPopupClosed(sender As Object, e As RoutedEventArgs)
        End Sub
        ' << radcallout-features-popupusage-events-example_1_add_event_handler_to_popupopening_in_xaml-vb

        ' >> radcallout-features-popupusage-events-example_6_remove_event_handlers-vb
        Public Sub RemoveSubscriptionToAllEvents()
            Call CalloutPopupService.RemovePopupOpeningHandler(Me.myPlacementTargetElement, New CalloutPopupOpeningEventHandler(AddressOf OnPopupOpening))
            Call CalloutPopupService.RemovePopupOpenedHandler(Me.myPlacementTargetElement, New RoutedEventHandler(AddressOf OnPopupOpened))
            Call CalloutPopupService.RemovePopupClosingHandler(Me.myPlacementTargetElement, New CalloutPopupClosingEventHandler(AddressOf OnPopupClosing))
            Call CalloutPopupService.RemovePopupClosedHandler(Me.myPlacementTargetElement, New RoutedEventHandler(AddressOf OnPopupClosed))
        End Sub

        ' << radcallout-features-popupusage-events-example_6_remove_event_handlers-vb
    End Class
End Namespace
