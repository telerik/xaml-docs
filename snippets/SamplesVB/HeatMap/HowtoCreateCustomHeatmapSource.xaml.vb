Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.HeatMap
Imports System.Windows
Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.HeatMap
    Public Partial Class HowtoCreateCustomHeatmapSource
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radheatmap-howto-create-custom-heatmap-source-example_1_creating_custom_data_item_that_will_store_the_information_for_each_cell_in_the_heatmap_control-vb
        Public Class CustomHeatMapItem
            ' Stores the color of the cell.
            Public Property Color As Color
            ' Stores the value of the cell.
            Public Property Value As Double
        End Class
        ' << radheatmap-howto-create-custom-heatmap-source-example_1_creating_custom_data_item_that_will_store_the_information_for_each_cell_in_the_heatmap_control-vb

        ' >> radheatmap-howto-create-custom-heatmap-source-example_2_implementing_the_iheatmapsource_interface-vb
        Public Class CustomHeatMapSource
            Implements IHeatMapSource
            Private array As CustomHeatMapItem(,)
            Public Sub New(array As CustomHeatMapItem(,))
                Me.array = array
            End Sub

            Public Property ItemsSource As IEnumerable Implements IHeatMapSource.ItemsSource
                Get
                    Return array
                End Get
                Set(value As IEnumerable)
                    array = CType(value, CustomHeatMapItem(,))
                End Set
            End Property

            Public ReadOnly Property RowsCount As Integer Implements IHeatMapSource.RowsCount
                Get
                    Return array.GetLength(0)
                End Get
            End Property

            Public ReadOnly Property ColumnsCount As Integer Implements IHeatMapSource.ColumnsCount
                Get
                    Return array.GetLength(1)
                End Get
            End Property

            Public Function GetDataItem(rowIndex As Integer, columnIndex As Integer) As Object Implements IHeatMapSource.GetDataItem
                Return array(rowIndex, columnIndex)
            End Function

            Public Function GetValue(rowIndex As Integer, columnIndex As Integer) As Double Implements IHeatMapSource.GetValue
                Return array(rowIndex, columnIndex).Value
            End Function

            ' Note that this method was implemented only to help us get the color from the array.
            ' The method is not required by the interface.
            Public Function GetColor(rowIndex As Integer, columnIndex As Integer) As Color
                Return array(rowIndex, columnIndex).Color
            End Function

            Public Sub Dispose() Implements IDisposable.Dispose
                array = Nothing
            End Sub
        End Class
        ' << radheatmap-howto-create-custom-heatmap-source-example_2_implementing_the_iheatmapsource_interface-vb

        ' >> radheatmap-howto-create-custom-heatmap-source-example_3_implementing_the_custom_heatmapdefinition-vb
        Public Class CustomHeatMapDefinition
            Inherits HeatMapDefinition
            Private sourceField As CustomHeatMapSource
            Public Sub New(source As CustomHeatMapSource)
                sourceField = source
            End Sub

            Protected Overrides ReadOnly Property Source As IHeatMapSource
                Get
                    Return sourceField
                End Get
            End Property

            Protected Overrides Function GetColor(rowIndex As Integer, columnIndex As Integer) As Integer
                Dim color = ToColorInt(sourceField.GetColor(rowIndex, columnIndex))
                Return color
            End Function

            Protected Overrides Function GetColumnHeader(index As Integer) As Object
                Return "Column " & index.ToString()
            End Function

            Protected Overrides Function GetRowHeader(index As Integer) As Object
                Return "Row " & index.ToString()
            End Function

            Protected Overrides Sub OnItemsSourceChanged()
            End Sub

            Private Shared Function ToColorInt(color As Color) As Integer
                Dim scaleApha = color.A / 255R
                Return color.A << 24 Or CByte(color.R * scaleApha) << 16 Or CByte(color.G * scaleApha) << 8 Or CByte(color.B * scaleApha)
            End Function
        End Class
        ' << radheatmap-howto-create-custom-heatmap-source-example_3_implementing_the_custom_heatmapdefinition-vb

        ' >> radheatmap-howto-create-custom-heatmap-source-example_5_populating_the_source_with_4_million_items_and_setting_the_heatmap_definition-vb

        Private Shared randomGenerator As Random = New Random()
        Private Shared colors As List(Of Color) = New List(Of Color) From {
            Media.Colors.Red,
            Media.Colors.DarkBlue,
            Media.Colors.Cornsilk,
            Media.Colors.DarkGoldenrod,
            Media.Colors.LightBlue
        }

        ' You can decide where to use this method. 
        ' For example, you can call it after the InitializeComponent() call of the view where the RadHeatMap control is used.
        Public Sub SetDefinition()
            Dim data = GetData(2000, 2000)
            Dim source As CustomHeatMapSource = New CustomHeatMapSource(data)
            Me.heatmap.Definition = New CustomHeatMapDefinition(source)
        End Sub

        Private Function GetData(rowsCount As Integer, columnsCount As Integer) As CustomHeatMapItem(,)
            Dim data = New CustomHeatMapItem(rowsCount - 1, columnsCount - 1) {}
            For row = 0 To rowsCount - 1
                For column = 0 To columnsCount - 1
                    data(row, column) = New CustomHeatMapItem With {
                        .Value = row + column,
                        .Color = colors(randomGenerator.Next(0, colors.Count))
                    }
                Next
            Next
            Return data
        End Function
        ' << radheatmap-howto-create-custom-heatmap-source-example_5_populating_the_source_with_4_million_items_and_setting_the_heatmap_definition-vb
    End Class
End Namespace
