Imports System.Windows
Imports System
Imports Telerik.Windows
Imports Telerik.Windows.Input.Touch

Namespace WpfApplication.SamplesCS.Touchmanager
    Public Partial Class GettingStarted
        Inherits Window

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block2Wrapper()
            ' >> touchmanager-getting-started-block_3-vb
            Call Telerik.Windows.Input.Touch.TouchManager.AddSwipeStartedEventHandler(Me.galleryContainer, New TouchEventHandler(AddressOf OnGallerySwipeStarted))
            Call Telerik.Windows.Input.Touch.TouchManager.AddSwipeEventHandler(Me.galleryContainer, New SwipeEventHandler(AddressOf OnGallerySwipe))
            Call Telerik.Windows.Input.Touch.TouchManager.AddSwipeFinishedEventHandler(Me.galleryContainer, New TouchEventHandler(AddressOf OnGallerySwipeFinished))

            Call Telerik.Windows.Input.Touch.TouchManager.AddSwipeInertiaStartedEventHandler(Me.galleryContainer, New RadRoutedEventHandler(AddressOf OnGallerySwipeInertiaStarted))
            Call Telerik.Windows.Input.Touch.TouchManager.AddSwipeInertiaEventHandler(Me.galleryContainer, New SwipeInertiaEventHandler(AddressOf OnGallerySwipeInertia))
            Call Telerik.Windows.Input.Touch.TouchManager.AddSwipeInertiaFinishedEventHandler(Me.galleryContainer, New RadRoutedEventHandler(AddressOf OnGallerySwipeInertiaFinished))
            ' << touchmanager-getting-started-block_3-vb
        End Sub

        ' >> touchmanager-getting-started-block_5-vb
        Private Sub OnGallerySwipe(sender As Object, args As SwipeEventArgs)
            args.Handled = True
            MoveGallery(args.HorizontalChange)
        End Sub

        Private Sub OnGallerySwipeInertia(sender As Object, args As SwipeInertiaEventArgs)
            args.Handled = True
            MoveGallery(args.HorizontalChange)
        End Sub

        Private Sub MoveGallery(horizontalOffset As Double)
            Dim margin = Me.galleryPanel.Margin
            Dim newLeft = margin.Left + horizontalOffset
            newLeft = Math.Min(newLeft, 0)
            newLeft = Math.Max(newLeft, Me.galleryContainer.ActualWidth - Me.galleryPanel.ActualWidth)
            Me.galleryPanel.Margin = New Thickness(newLeft, margin.Top, margin.Right, margin.Bottom)
        End Sub
        ' << touchmanager-getting-started-block_5-vb

        ' >> touchmanager-getting-started-block_7-vb
        Private Sub OnGallerySwipeStarted(sender As Object, args As TouchEventArgs)
            args.Handled = True
        End Sub

        Private Sub OnGallerySwipeFinished(sender As Object, args As TouchEventArgs)
            args.Handled = True
        End Sub

        Private Sub OnGallerySwipeInertiaStarted(sender As Object, e As RadRoutedEventArgs)
            e.Handled = True
        End Sub

        Private Sub OnGallerySwipeInertiaFinished(sender As Object, e As RadRoutedEventArgs)
            e.Handled = True
        End Sub
        ' << touchmanager-getting-started-block_7-vb

    End Class
End Namespace
