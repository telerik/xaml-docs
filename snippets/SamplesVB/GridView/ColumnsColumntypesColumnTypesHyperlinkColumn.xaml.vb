Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsColumntypesColumnTypesHyperlinkColumn
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-columns-columntypes-column-types-hyperlink-column-example_1_the_club_class-vb
        Public Class Club
            Inherits ViewModelBase
            Private nameField As String
            Public Property Name As String
                Get
                    Return nameField
                End Get
                Set(value As String)
                    If Not Equals(value, nameField) Then
                        nameField = value
                        OnPropertyChanged("Name")
                    End If
                End Set
            End Property

            Private teamUrlField As String
            Public Property TeamUrl As String
                Get
                    Return teamUrlField
                End Get
                Set(value As String)
                    If Not Equals(value, teamUrlField) Then
                        teamUrlField = value
                        OnPropertyChanged("TeamUrl")
                    End If
                End Set
            End Property
        End Class
        ' << radgridview-columns-columntypes-column-types-hyperlink-column-example_1_the_club_class-vb
    End Class
End Namespace
