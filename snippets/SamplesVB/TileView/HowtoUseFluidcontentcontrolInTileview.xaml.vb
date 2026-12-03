Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Linq
Imports System.Windows
Imports System.Windows.Data
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.TileView
    Public Partial Class HowtoUseFluidcontentcontrolInTileview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub




        ' >> radtileview-howto-use-fluidcontentcontrol-in-tileview-block_5-vb
        Public Sub SetTileViewItemsSource()
            Me.radTileView.ItemsSource = TileInfo.GenerateItems()
        End Sub
        ' << radtileview-howto-use-fluidcontentcontrol-in-tileview-block_5-vb

    End Class
    ' >> radtileview-howto-use-fluidcontentcontrol-in-tileview-block_1-vb
    Public Class TileInfo
        Inherits ViewModelBase
        Private _contentState As ContentState

        Public Property Header As String
        Public Property SmallImage As Uri
        Public Property Image As Uri
        Public Property LargeImage As Uri

        Public Property ContentState As ContentState
            Get
                Return _contentState
            End Get
            Set(value As ContentState)
                _contentState = value
                MyBase.OnPropertyChanged("ContentState")
            End Set
        End Property

        Public Sub New()
            SmallImage = New Uri("Images/SmallImage.png", UriKind.Relative)
            Image = New Uri("Images/Image.png", UriKind.Relative)
            LargeImage = New Uri("Images/LargeImage.png", UriKind.Relative)
        End Sub

        Public Shared Function GenerateItems() As IList(Of Object)
            Dim result = New ObservableCollection(Of Object)()
            For Each num In Enumerable.Range(1, 12)
                result.Add(New TileInfo() With {
                    .Header = String.Format("Item {0}", num)
                })
            Next
            Return result
        End Function
    End Class

    Public Enum ContentState
        SmallContent = 1
        NormalContent = 0
        LargeContent = 2
    End Enum
    ' << radtileview-howto-use-fluidcontentcontrol-in-tileview-block_1-vb

    ' >> radtileview-howto-use-fluidcontentcontrol-in-tileview-block_3-vb
    Public Class FluidContentStateConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Dim contentState = CType(value, ContentState)
            Select Case contentState
                Case ContentState.SmallContent
                    Return FluidContentControlState.Small
                Case ContentState.NormalContent
                    Return FluidContentControlState.Normal
                Case ContentState.LargeContent
                    Return FluidContentControlState.Large
                Case Else
                    Return FluidContentControlState.Normal
            End Select
        End Function

        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Dim fluidState = CType(value, FluidContentControlState)
            Select Case fluidState
                Case FluidContentControlState.Small
                    Return ContentState.SmallContent
                Case FluidContentControlState.Normal
                    Return ContentState.NormalContent
                Case FluidContentControlState.Large
                    Return ContentState.LargeContent
                Case Else
                    Return ContentState.NormalContent
            End Select
        End Function
    End Class
    ' << radtileview-howto-use-fluidcontentcontrol-in-tileview-block_3-vb
    ' >> radtileview-howto-use-fluidcontentcontrol-in-tileview-block_2-vb
    Public Class TileStateConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Dim contentState = CType(value, ContentState)
            Select Case contentState
                Case ContentState.SmallContent
                    Return TileViewItemState.Minimized
                Case ContentState.NormalContent
                    Return TileViewItemState.Restored
                Case ContentState.LargeContent
                    Return TileViewItemState.Maximized
                Case Else
                    Return TileViewItemState.Restored
            End Select
        End Function

        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Dim tileState = CType(value, TileViewItemState)
            Select Case tileState
                Case TileViewItemState.Minimized
                    Return ContentState.SmallContent
                Case TileViewItemState.Restored
                    Return ContentState.NormalContent
                Case TileViewItemState.Maximized
                    Return ContentState.LargeContent
                Case Else
                    Return ContentState.NormalContent
            End Select
        End Function
    End Class
    ' << radtileview-howto-use-fluidcontentcontrol-in-tileview-block_2-vb
End Namespace
