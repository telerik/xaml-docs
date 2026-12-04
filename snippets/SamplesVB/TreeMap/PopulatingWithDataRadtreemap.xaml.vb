Imports System.Windows
Imports System.Collections.Generic
Imports System.Linq

Namespace WpfApplication.SamplesCS.TreeMap
    Public Partial Class PopulatingWithDataRadtreemap
        Inherits Window


        ' >> radtreemap-populating-with-data-radtreemap-block_2-vb
        Public Interface IDiskItem
            ReadOnly Property Name As String
            ReadOnly Property Size As Long
            ReadOnly Property Children As IEnumerable(Of IDiskItem)
        End Interface
        ' << radtreemap-populating-with-data-radtreemap-block_2-vb

        ' >> radtreemap-populating-with-data-radtreemap-block_4-vb
        Public Class Folder
            Implements IDiskItem
            Private _name As String
            Private _children As IEnumerable(Of IDiskItem)

            Public Sub New(name As String, children As IEnumerable(Of IDiskItem))
                _name = name
                _children = children
            End Sub

            Public ReadOnly Property Name As String Implements IDiskItem.Name
                Get
                    Return _name
                End Get
            End Property

            Public ReadOnly Property Size As Long Implements IDiskItem.Size
                Get
                    Return Children.Sum(Function(child) child.Size)
                End Get
            End Property

            Public ReadOnly Property Children As IEnumerable(Of IDiskItem) Implements IDiskItem.Children
                Get
                    Return _children
                End Get
            End Property
        End Class

        Public Class File
            Implements IDiskItem
            Private _name As String
            Private _size As Long

            Public Sub New(name As String, size As Long)
                _name = name
                _size = size
            End Sub

            Public ReadOnly Property Name As String Implements IDiskItem.Name
                Get
                    Return _name
                End Get
            End Property

            Public ReadOnly Property Size As Long Implements IDiskItem.Size
                Get
                    Return _size
                End Get
            End Property

            Public ReadOnly Property Children As IEnumerable(Of IDiskItem) Implements IDiskItem.Children
                Get
                    Return Nothing
                End Get
            End Property
        End Class
        ' << radtreemap-populating-with-data-radtreemap-block_4-vb

        ' >> radtreemap-populating-with-data-radtreemap-block_7-vb
        Public Sub New() ' MainWindow in WPF
            Me.InitializeComponent()
            Dim datasource = New List(Of IDiskItem)() From {
                            New Folder("Windows", New List(Of IDiskItem)() From {
                     New Folder("Fonts", New List(Of IDiskItem)() From {
                        New File("Arial", 256),
                        New File("Tahoma", 246)
                    }),
                     New Folder("Logs", New List(Of IDiskItem)() From {
                        New File("Log1.log", 112),
                        New File("Log2.log", 156)
                    })
                }),
                New Folder("My Documents", New List(Of IDiskItem)() From {
                    New File("Document1.txt", 88),
                    New File("Document2.txt", 55)
                }),
                New File("pagefile.sys", 114)
            }
            Me.treeMap1.ItemsSource = datasource
        End Sub
        ' << radtreemap-populating-with-data-radtreemap-block_7-vb

    End Class
End Namespace
