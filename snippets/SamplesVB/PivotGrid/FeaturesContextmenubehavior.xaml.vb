Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.FieldList
Imports Telerik.Pivot.Core

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesContextmenubehavior
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub


        Public Class CustomContextMenuBehavior2
            Inherits FieldListContextMenuBehavior
            ' >> radpivotgrid-features-contextmenubehavior-block_3-vb
            Protected Overrides Function CreateContextMenu(dataContext As Object) As RadContextMenu
                Dim contextMenu = MyBase.CreateContextMenu(dataContext)
                Dim menuItem As RadMenuItem = Nothing
                If TypeOf dataContext Is PropertyGroupDescription Then
                    Dim itemToRemove As RadMenuItem = Nothing
                    For Each item In contextMenu.Items

                        If (CSharpImpl.__Assign(menuItem, TryCast(item, RadMenuItem)) IsNot Nothing) AndAlso menuItem.Header IsNot Nothing AndAlso menuItem.Header.Equals("Label Filter") Then
                            itemToRemove = menuItem
                            Exit For
                        End If
                    Next

                    If itemToRemove IsNot Nothing Then
                        contextMenu.Items.Remove(itemToRemove)
                    End If

                    contextMenu.Items.Add(New RadMenuItem With {
                        .Header = "Custom Menu Item",
                        .Command = New DelegateCommand(AddressOf OnCustomMenuItemClickExecute)
                    })
                End If
                Return contextMenu
            End Function

            Private Sub OnCustomMenuItemClickExecute(obj As Object)
                MessageBox.Show("Clicked")
            End Sub

            Private Class CSharpImpl
                <Obsolete("Please refactor calling code to use normal Visual Basic assignment")>
                Shared Function __Assign(Of T)(ByRef target As T, value As T) As T
                    target = value
                    Return value
                End Function
            End Class
            ' << radpivotgrid-features-contextmenubehavior-block_3-vb
        End Class
        ' >> radpivotgrid-features-contextmenubehavior-block_6-vb
        Public Sub SetBehavior()
            Dim customContextMenuBehavior = New CustomContextMenuBehavior()
            FieldListContextMenuBehavior.SetBehavior(Me.radPivotFieldList, customContextMenuBehavior)
        End Sub
        ' << radpivotgrid-features-contextmenubehavior-block_6-vb

    End Class
    ' >> radpivotgrid-features-contextmenubehavior-block_1-vb
    Public Class CustomContextMenuBehavior
        Inherits FieldListContextMenuBehavior
        Protected Overrides Function CreateContextMenu(dataContext As Object) As RadContextMenu
            Dim contextMenu = MyBase.CreateContextMenu(dataContext)
            Return contextMenu
        End Function
    End Class
    ' << radpivotgrid-features-contextmenubehavior-block_1-vb
End Namespace
