Imports System.Windows
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.ComponentModel
Imports System.Dynamic
Imports System.Windows.Controls
Imports System.Runtime.InteropServices

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class HowToUseMixedClrDlrProperties
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-how-to-use-mixed-clr-dlr-properties-example_1_dynamicobject_implementation-vb
        Public Class RowInfo
            Inherits DynamicObject
            Implements INotifyPropertyChanged
            Private idField As Integer
            Private ReadOnly data As IDictionary(Of String, Object) = New Dictionary(Of String, Object)()

            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

            ' CLR property
            Public Property Id As Integer
                Get
                    Return idField
                End Get
                Set(value As Integer)
                    idField = value
                    OnPropertyChanged("Id")
                End Set
            End Property

            Public Overrides Function GetDynamicMemberNames() As IEnumerable(Of String)
                Return data.Keys
            End Function

            Public Overrides Function TryGetMember(binder As GetMemberBinder, <Out> ByRef result As Object) As Boolean
                If Equals(binder.Name, NameOf(Me.Id)) Then
                    result = Id
                Else
                    result = Me(binder.Name)
                End If

                Return True
            End Function

            Public Overrides Function TrySetMember(binder As SetMemberBinder, value As Object) As Boolean
                Me(binder.Name) = value
                Return True
            End Function

            Default Public Property Item(columnName As String) As Object
                Get
                    If data.ContainsKey(columnName) Then
                        Return data(columnName)
                    End If
                    Return Nothing
                End Get
                Set(value As Object)
                    If Not data.ContainsKey(columnName) Then
                        data.Add(columnName, value)
                        OnPropertyChanged(columnName)
                    Else
                        If data(columnName) IsNot value Then
                            data(columnName) = value
                            OnPropertyChanged(columnName)
                        End If
                    End If
                End Set
            End Property

            Private Sub OnPropertyChanged(propertyName As String)
                RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
            End Sub
        End Class
        ' << radgridview-how-to-use-mixed-clr-dlr-properties-example_1_dynamicobject_implementation-vb

        Public Class MyUserControl
            Inherits UserControl
            Public Sub InitializeComponent()
            End Sub

            ' >> radgridview-how-to-use-mixed-clr-dlr-properties-example_2_populating_with_data-vb
            Public Sub New()
                InitializeComponent()

                Dim data = New ObservableCollection(Of RowInfo)()
                For i = 0 To 99
                    Dim row = New RowInfo() With {
                        .Id = i
                    }
                    For j = 0 To 4
                        row(String.Format("Column{0}", j)) = String.Format("Cell {0} {1}", i, j)
                    Next

                    data.Add(row)
                Next

                DataContext = data
            End Sub
            ' << radgridview-how-to-use-mixed-clr-dlr-properties-example_2_populating_with_data-vb
        End Class
    End Class
End Namespace
