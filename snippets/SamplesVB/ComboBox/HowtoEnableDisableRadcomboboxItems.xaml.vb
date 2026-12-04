Imports System.Collections.ObjectModel
Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.ComboBox
    Public Partial Class HowtoEnableDisableRadcomboboxItems
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub




    End Class


    ' >> radcombobox-howto-enable-disable-radcombobox-items-example_3_create_a_collection_of_objects-vb
    Public Class Item
        Inherits ViewModelBase
        Public Property Id As Integer
        Public Property Text As String
    End Class
    ' << radcombobox-howto-enable-disable-radcombobox-items-example_3_create_a_collection_of_objects-vb
    ' >> radcombobox-howto-enable-disable-radcombobox-items-example_4_create_the_viewmodel-vb
    Public Class MainViewModel
        Inherits ViewModelBase
        Private itemsField As ObservableCollection(Of Item)

        Public ReadOnly Property Items As ObservableCollection(Of Item)
            Get
                If itemsField Is Nothing Then
                    itemsField = New ObservableCollection(Of Item)()
                    For i = 0 To 19
                        itemsField.Add(New Item() With {
                            .Id = i,
                            .Text = "Item " & i.ToString()
                        })
                    Next
                End If
                Return itemsField
            End Get
        End Property
    End Class
    ' << radcombobox-howto-enable-disable-radcombobox-items-example_4_create_the_viewmodel-vb
    ' >> radcombobox-howto-enable-disable-radcombobox-items-example_6_create_a_custom_logic_class-xaml
    Public Class EnableDisableSelector
        Inherits StyleSelector
        Public Property EnableStyle As Style
        Public Property DisableStyle As Style

        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            If TryCast(item, Item).Id Mod 2 = 1 Then
                Return DisableStyle
            Else
                Return EnableStyle
            End If
        End Function
    End Class
    ' << radcombobox-howto-enable-disable-radcombobox-items-example_6_create_a_custom_logic_class-xaml
End Namespace
