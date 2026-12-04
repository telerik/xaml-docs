Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TabbedWindow
    Public Partial Class DataBinding
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

    End Class
End Namespace

Namespace DataBinding
    Public Partial Class TabbedWindow
        Inherits RadTabbedWindow
        Public Sub New()
            ' InitializeComponent();
        End Sub
    End Class

    ' >> radtabbedwindow-data-binding-block_1-vb
    Public Class Tab
        Inherits ViewModelBase
        Private headerField As String
        Private contentField As String

        Public Property Header As String
            Get
                Return headerField
            End Get
            Set(value As String)
                If Not Equals(value, headerField) Then
                    headerField = value
                    OnPropertyChanged("Header")
                End If
            End Set
        End Property

        Public Property Content As String
            Get
                Return contentField
            End Get
            Set(value As String)
                If Not Equals(value, contentField) Then
                    contentField = value
                    OnPropertyChanged("Content")
                End If
            End Set
        End Property
    End Class
    ' << radtabbedwindow-data-binding-block_1-vb

    ' >> radtabbedwindow-data-binding-block_2-vb
    Public Class TabbedWindowViewModel
        Inherits ViewModelBase
        Private tabsField As ObservableCollection(Of Tab)

        Public ReadOnly Property Tabs As ObservableCollection(Of Tab)
            Get
                If tabsField Is Nothing Then
                    tabsField = New ObservableCollection(Of Tab)()
                    tabsField.Add(New Tab() With {
                        .Header = "Progress",
                        .Content = "Progress Content"
                    })
                    tabsField.Add(New Tab() With {
                        .Header = "Microsoft",
                        .Content = "Microsoft Content"
                    })
                    tabsField.Add(New Tab() With {
                        .Header = "Google",
                        .Content = "Google Content"
                    })
                End If

                Return tabsField
            End Get
        End Property
    End Class
    ' << radtabbedwindow-data-binding-block_2-vb
End Namespace
