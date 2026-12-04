Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Media.Imaging.Commands
Imports Telerik.Windows.Media.Imaging
Imports System.Windows.Controls
Imports System.Windows.Media
Imports Telerik.Windows.Media.Imaging.Tools.UI
Imports Telerik.Windows.Media.Imaging.Tools
Imports System

Namespace WpfApplication.SamplesCS.ImageEditor
    Public Partial Class HowToHowtoCustomTool
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radimageeditor-how-to-howto-custom-tool-example_1_create_a_tool-vb
        ' << radimageeditor-how-to-howto-custom-tool-example_1_create_a_tool-vb
        Public Class WatermarkTool
            Implements Tools.ITool
            Private Shared _DefaultOpacity As Object, _DefaultScale As Object, _DefaultRotation As Object

            Public Shared Property DefaultOpacity As Object
                Get
                    Return _DefaultOpacity
                End Get
                Friend Set(value As Object)
                    _DefaultOpacity = value
                End Set
            End Property

            Public Shared Property DefaultScale As Object
                Get
                    Return _DefaultScale
                End Get
                Friend Set(value As Object)
                    _DefaultScale = value
                End Set
            End Property

            Public Shared Property DefaultRotation As Object
                Get
                    Return _DefaultRotation
                End Get
                Friend Set(value As Object)
                    _DefaultRotation = value
                End Set
            End Property

            Public ReadOnly Property IsPreviewOverlay As Boolean Implements Tools.ITool.IsPreviewOverlay
                Get
                    Return CSharpImpl.__Throw(Of Object)(New NotImplementedException())
                End Get
            End Property

            Public ReadOnly Property IsDirty As Boolean Implements Tools.ITool.IsDirty
                Get
                    Return CSharpImpl.__Throw(Of Object)(New NotImplementedException())
                End Get
            End Property

            Public ReadOnly Property AffectsLayout As Boolean Implements Tools.ITool.AffectsLayout
                Get
                    Return CSharpImpl.__Throw(Of Object)(New NotImplementedException())
                End Get
            End Property

            Public ReadOnly Property IsResetSettingsSupported As Boolean Implements Tools.ITool.IsResetSettingsSupported
                Get
                    Return CSharpImpl.__Throw(Of Object)(New NotImplementedException())
                End Get
            End Property

            Public Sub AttachUI(previewInitInfo As ToolInitInfo) Implements Tools.ITool.AttachUI
                Throw New NotImplementedException()
            End Sub

            Public Sub DetachUI() Implements Tools.ITool.DetachUI
                Throw New NotImplementedException()
            End Sub

            Public Function GetCommand() As IImageCommand Implements Tools.ITool.GetCommand
                Throw New NotImplementedException()
            End Function

            Public Function GetContext() As Object Implements Tools.ITool.GetContext
                Throw New NotImplementedException()
            End Function

            Public Function GetSettingsUI() As UIElement Implements Tools.ITool.GetSettingsUI
                Throw New NotImplementedException()
            End Function

            Public Sub ResetSettings() Implements Tools.ITool.ResetSettings
                Throw New NotImplementedException()
            End Sub

            Private Class CSharpImpl
                <Obsolete("Please refactor calling code to use normal throw statements")>
                Shared Function __Throw(Of T)(ByVal e As Exception) As T
                    Throw e
                End Function
            End Class
        End Class


        ' >> radimageeditor-how-to-howto-custom-tool-example_2_create_command-vb
        Private watermarkCommandField As WatermarkCommand
        Public Class WatermarkCommand
            Implements IImageCommand
            Public Function Execute(source As RadBitmap, context As Object) As RadBitmap Implements IImageCommand.Execute
                Dim myContext = CType(context, WatermarkCommandContext)
                Dim grid As Grid = New Grid()
                grid.Children.Add(New Image() With {
    .Source = source.Bitmap,
    .Stretch = Stretch.None
})

                Dim image As Image = New Image() With {
    .Source = myContext.Image.Bitmap,
    .Stretch = Stretch.None,
    .Opacity = myContext.Opacity
}

                Dim scaleTransform As ScaleTransform = New ScaleTransform()
                scaleTransform.ScaleX = myContext.Scale
                scaleTransform.ScaleY = myContext.Scale

                Dim rotateTransform As RotateTransform = New RotateTransform()
                rotateTransform.Angle = myContext.Rotation

                Dim transform As TransformGroup = New TransformGroup()
                transform.Children.Add(rotateTransform)
                transform.Children.Add(scaleTransform)

                image.RenderTransform = transform
                image.RenderTransformOrigin = New Point(0.5, 0.5)

                grid.Children.Add(image)
                Return New RadBitmap(source.Width, source.Height, grid)
            End Function
        End Class
        ' << radimageeditor-how-to-howto-custom-tool-example_2_create_command-vb

        ' >> radimageeditor-how-to-howto-custom-tool-example_3_create_command_context-vb
        Public Class WatermarkCommandContext
            Private _Opacity As Double, _Rotation As Double, _Scale As Double, _Image As Telerik.Windows.Media.Imaging.RadBitmap

            Public Property Opacity As Double
                Get
                    Return _Opacity
                End Get
                Private Set(value As Double)
                    _Opacity = value
                End Set
            End Property

            Public Property Rotation As Double
                Get
                    Return _Rotation
                End Get
                Private Set(value As Double)
                    _Rotation = value
                End Set
            End Property

            Public Property Scale As Double
                Get
                    Return _Scale
                End Get
                Private Set(value As Double)
                    _Scale = value
                End Set
            End Property

            Public Property Image As RadBitmap
                Get
                    Return _Image
                End Get
                Private Set(value As RadBitmap)
                    _Image = value
                End Set
            End Property
            Public Sub New(opacity As Double, rotation As Double, scale As Double, image As RadBitmap)
                Me.Opacity = opacity
                Me.Rotation = rotation
                Me.Scale = scale
                Me.Image = image
            End Sub
        End Class
        ' << radimageeditor-how-to-howto-custom-tool-example_3_create_command_context-vb

        ' >> radimageeditor-how-to-howto-custom-tool-example_5_interaction_logic_for_tool_settings-vb
        Public Partial Class WatermarkToolSettings
            Inherits ToolSettingsHeader

            Public Sub New()
                InitializeComponent()
                opacity.Value = WatermarkTool.DefaultOpacity
                scale.Value = WatermarkTool.DefaultScale
                rotation.Value = WatermarkTool.DefaultRotation
            End Sub
            ' << radimageeditor-how-to-howto-custom-tool-example_5_interaction_logic_for_tool_settings-vb
            Private rotation As RotationExample
            Private scale As ScaleExample
            Private opacity As OpacityExample
            Private Sub InitializeComponent()
            End Sub
        End Class

        Public Partial Class WatermarkToolSettings2
            Inherits ToolSettingsHeader

            Private _DefaultScale As Object, _DefaultRotation As Object, _DefaultOpacity As Object
            Private currnetEditor As RadImageEditor
            Private previewPanel As Panel
            Private watermarkImage As UIElement
            Private isDirty As Boolean
            Private settings As Settings

            Public Property DefaultScale As Object
                Get
                    Return _DefaultScale
                End Get
                Private Set(value As Object)
                    _DefaultScale = value
                End Set
            End Property

            Public Property DefaultRotation As Object
                Get
                    Return _DefaultRotation
                End Get
                Private Set(value As Object)
                    _DefaultRotation = value
                End Set
            End Property

            Public Property DefaultOpacity As Object
                Get
                    Return _DefaultOpacity
                End Get
                Private Set(value As Object)
                    _DefaultOpacity = value
                End Set
            End Property

            Private Sub UpdateScaleFactor()
                Throw New NotImplementedException()
            End Sub
            Private Sub currnetEditor_ScaleFactorChanged(sender As Object, e As SizeChangedEventArgs)
                Throw New NotImplementedException()
            End Sub
            Private Sub currnetEditor_ScaleFactorChanged(sender As Object, e As EventArgs)
                Throw New NotImplementedException()
            End Sub

            ' >> radimageeditor-how-to-howto-custom-tool-example_6_implement_ui_settings_related_methods-vb
            Public Sub AttachUI(previewInitInfo As ToolInitInfo)
                currnetEditor = previewInitInfo.ImageEditor
                previewPanel = previewInitInfo.PreviewPanel
                AddHandler currnetEditor.ScaleFactorChanged, AddressOf currnetEditor_ScaleFactorChanged
                AddHandler previewPanel.SizeChanged, AddressOf currnetEditor_ScaleFactorChanged
                previewPanel.Children.Add(watermarkImage)
                UpdateScaleFactor()
            End Sub



            Public Sub DetachUI()
                RemoveHandler currnetEditor.ScaleFactorChanged, AddressOf currnetEditor_ScaleFactorChanged
                RemoveHandler previewPanel.SizeChanged, AddressOf currnetEditor_ScaleFactorChanged
                previewPanel.Children.Clear()
                currnetEditor = Nothing
                previewPanel = Nothing
            End Sub
            Public Sub ResetSettings()
                isDirty = False
                settings.opacity.Value = DefaultOpacity
                settings.rotation.Value = DefaultRotation
                settings.scale.Value = DefaultScale
            End Sub
            ' << radimageeditor-how-to-howto-custom-tool-example_6_implement_ui_settings_related_methods-vb


        End Class
        Private Class Settings
            Friend opacity As OpacityExample
            Friend rotation As RotationExample
            Friend scale As ScaleExample


        End Class
        Friend Class ScaleExample
            Private _Value As Object

            Public Property Value As Object
                Get
                    Return _Value
                End Get
                Friend Set(value As Object)
                    _Value = value
                End Set
            End Property
        End Class

        Friend Class RotationExample
            Private _Value As Object

            Public Property Value As Object
                Get
                    Return _Value
                End Get
                Friend Set(value As Object)
                    _Value = value
                End Set
            End Property
        End Class
        Friend Class OpacityExample
            Private _Value As Object

            Public Property Value As Object
                Get
                    Return _Value
                End Get
                Friend Set(value As Object)
                    _Value = value
                End Set
            End Property
        End Class
    End Class

End Namespace
