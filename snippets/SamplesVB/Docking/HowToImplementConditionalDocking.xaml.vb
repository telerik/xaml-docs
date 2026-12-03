Imports System.Windows

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class HowToImplementConditionalDocking
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddocking-how-to-implement-conditional-docking-block_3-vb
        Private Sub radDocking_PreviewShowCompass(sender As Object, e As Telerik.Windows.Controls.Docking.PreviewShowCompassEventArgs)
            e.Compass.IsLeftIndicatorVisible = False
        End Sub
        ' << raddocking-how-to-implement-conditional-docking-block_3-vb

        ' >> raddocking-how-to-implement-conditional-docking-block_4-vb
        Private Sub radDocking_PreviewShowCompass1(sender As Object, e As Telerik.Windows.Controls.Docking.PreviewShowCompassEventArgs)
            e.Compass.IsLeftIndicatorVisible = False
            e.Compass.IsTopIndicatorVisible = False
        End Sub
        ' << raddocking-how-to-implement-conditional-docking-block_4-vb

        ' >> raddocking-how-to-implement-conditional-docking-block_5-vb
        Private Sub radDocking_PreviewShowCompass2(sender As Object, e As Telerik.Windows.Controls.Docking.PreviewShowCompassEventArgs)
            e.Compass.IsLeftIndicatorVisible = False
            e.Compass.IsTopIndicatorVisible = False
            e.Compass.IsRightIndicatorVisible = False
        End Sub
        ' << raddocking-how-to-implement-conditional-docking-block_5-vb

        ' >> raddocking-how-to-implement-conditional-docking-block_6-vb
        Private Sub radDocking_PreviewShowCompass3(sender As Object, e As Telerik.Windows.Controls.Docking.PreviewShowCompassEventArgs)
            e.Compass.IsLeftIndicatorVisible = False
            e.Compass.IsTopIndicatorVisible = False
            e.Compass.IsRightIndicatorVisible = False
            e.Compass.IsBottomIndicatorVisible = False
        End Sub
        ' << raddocking-how-to-implement-conditional-docking-block_6-vb

        ' >> raddocking-how-to-implement-conditional-docking-block_7-vb
        Private Sub radDocking_PreviewShowCompass4(sender As Object, e As Telerik.Windows.Controls.Docking.PreviewShowCompassEventArgs)
            e.Compass.IsLeftIndicatorVisible = False
            e.Compass.IsTopIndicatorVisible = False
            e.Compass.IsRightIndicatorVisible = False
            e.Compass.IsBottomIndicatorVisible = False
            e.Compass.IsCenterIndicatorVisible = False
        End Sub
        ' << raddocking-how-to-implement-conditional-docking-block_7-vb
    End Class
End Namespace
