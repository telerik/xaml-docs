Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class HowToHowtoUseMvvmInRadribbonview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
    ' >> radribbonview-how-to-howto-use-mvvm-in-radribbonview-block_2-vb
    Public Class MainViewModel
        Inherits ViewModelBase
        Public ReadOnly Property Tabs As ObservableCollection(Of TabViewModel)
            Get
                Dim lTabs = New ObservableCollection(Of TabViewModel)()
                For i = 1 To 5
                    lTabs.Add(New TabViewModel() With {
                        .Text = "Tab " & i.ToString()
                    })
                Next

                Return lTabs
            End Get
        End Property
    End Class
    Public Class TabViewModel
        Public Property Text As String

        Public ReadOnly Property Groups As ObservableCollection(Of GroupViewModel)
            Get
                Dim lGroups = New ObservableCollection(Of GroupViewModel)()
                For i = 1 To 2
                    lGroups.Add(New GroupViewModel() With {
                        .Text = "Group " & i.ToString()
                    })
                Next

                Return lGroups
            End Get
        End Property
    End Class
    Public Class GroupViewModel
        Public Property Text As String

        Public ReadOnly Property Buttons As ObservableCollection(Of ButtonViewModel)
            Get
                Dim lButtons = New ObservableCollection(Of ButtonViewModel)()
                For i = 1 To 2
                    lButtons.Add(New ButtonViewModel() With {
                        .Text = "Button " & i.ToString()
                    })
                Next

                Return lButtons
            End Get
        End Property
    End Class
    Public Class ButtonViewModel
        Public Property Text As String
    End Class
    ' << radribbonview-how-to-howto-use-mvvm-in-radribbonview-block_2-vb
End Namespace
