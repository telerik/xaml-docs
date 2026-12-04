Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.ComponentModel.DataAnnotations

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class HierarchicalGridviewIsexpandedbindingAndIsexpandablebinding
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-hierarchical-gridview-isexpandedbinding-and-isexpandablebinding-example_1_defining_the_business_model-vb
        Public Class WarehouseItem
            Private isExpandedField As Boolean
            Private nameField As String

            Public Sub New(name As String, Optional isExpanded As Boolean = True)
                Me.Name = name
                Me.IsExpanded = isExpanded
                Items = New ObservableCollection(Of WarehouseItem)()
            End Sub

            Public Property Name As String
                Get
                    Return nameField
                End Get
                Set(value As String)
                    nameField = value
                End Set
            End Property

            Public Property IsExpanded As Boolean
                Get
                    Return isExpandedField
                End Get
                Set(value As Boolean)

                    isExpandedField = value

                End Set
            End Property

            <Display(AutoGenerateField:=False)>
            Public Property Items As ObservableCollection(Of WarehouseItem)

        End Class
        ' << radgridview-hierarchical-gridview-isexpandedbinding-and-isexpandablebinding-example_1_defining_the_business_model-vb

        ' >> radgridview-hierarchical-gridview-isexpandedbinding-and-isexpandablebinding-example_2_create_sample_data-vb
        Public Class MyDataContext
            Private warehouseDataField As ObservableCollection(Of WarehouseItem)
            Public ReadOnly Property WarehouseData As ObservableCollection(Of WarehouseItem)
                Get
                    If warehouseDataField Is Nothing Then
                        warehouseDataField = New ObservableCollection(Of WarehouseItem)()
                        Dim drinks = New WarehouseItem("Drinks")
                        drinks.Items.Add(New WarehouseItem("Water"))
                        Dim tea = New WarehouseItem("Tea")
                        tea.Items.Add(New WarehouseItem("Black"))
                        tea.Items.Add(New WarehouseItem("Green"))
                        drinks.Items.Add(tea)
                        drinks.Items.Add(New WarehouseItem("Coffee"))
                        warehouseDataField.Add(drinks)

                        Dim vegetables = New WarehouseItem("Vegetables")
                        vegetables.Items.Add(New WarehouseItem("Tomato"))
                        vegetables.Items.Add(New WarehouseItem("Carrot"))
                        vegetables.Items.Add(New WarehouseItem("Onion"))
                        warehouseDataField.Add(vegetables)

                        Dim fruits = New WarehouseItem("Fruits")
                        fruits.Items.Add(New WarehouseItem("Cherry"))
                        fruits.Items.Add(New WarehouseItem("Apple"))
                        fruits.Items.Add(New WarehouseItem("Melon"))
                        warehouseDataField.Add(fruits)
                    End If

                    Return warehouseDataField
                End Get
            End Property
        End Class
        ' << radgridview-hierarchical-gridview-isexpandedbinding-and-isexpandablebinding-example_2_create_sample_data-vb
    End Class
End Namespace
