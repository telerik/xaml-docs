Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Input
Imports Telerik.Windows.Controls.Map
Imports System.Linq

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesZoomModes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radmap-features-zoom-modes-block_9-vb
            map.MapZoomBar.RegisterSetZoomLevelCommand(zoomLevel, label, presetDataTemplate, New Uri(imagePath, UriKind.RelativeOrAbsolute))
            ' << radmap-features-zoom-modes-block_9-vb
        End Sub

        Private map As RadMap = New RadMap()
        Private zoomLevel As Integer
        Private label As String
        Private presetDataTemplate As DataTemplate
        Private imagePath As String

        ' >> radmap-features-zoom-modes-block_8-vb
        Public Sub SubscribeInitializeCompleted()
            Me.InitializeComponent()
            AddHandler map.InitializeCompleted, AddressOf map_InitializeCompleted
        End Sub

        Private Sub map_InitializeCompleted(sender As Object, e As EventArgs)
            SetCustomZoomLevelLabel(18, "My Level")
        End Sub

        Private Sub SetCustomZoomLevelLabel(zoomLevel As Integer, label As String)
            Dim description As CommandDescription = (From cmd In map.MapZoomBar.Commands Where CInt(cmd.CommandParameter) = zoomLevel Select cmd).FirstOrDefault()
            If description IsNot Nothing Then
                Dim command As RoutedUICommand = TryCast(description.Command, RoutedUICommand)
                If command IsNot Nothing Then
                    command.Text = label
                End If
            End If
        End Sub
        ' << radmap-features-zoom-modes-block_8-vb



    End Class
End Namespace
