Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.ComponentModel
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Data
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.GridView
Imports Telerik.Windows.Data
Imports WpfApplication.SamplesCS.PropertyGrid

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsHowToCreateCustomColumnEditor
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-columns-how-to-create-custom-column-editor-example_3_populating_radgridview-vb
            Me.radGridView.ItemsSource = Club.GetClubs()
            ' << radgridview-columns-how-to-create-custom-column-editor-example_3_populating_radgridview-vb
        End Sub

        ' >> radgridview-columns-how-to-create-custom-column-editor-example_1_business_object_definition-vb
        Public Class Club
            Implements INotifyPropertyChanged
            Private nameField As String
            Private establishedField As Date
            Private stadiumCapacityField As Integer
            Private captainField As Captain

            Public Sub New(name As String, established As Date, stadiumCapacity As Integer, captain As Captain)
                nameField = name
                establishedField = established
                stadiumCapacityField = stadiumCapacity
                captainField = captain
            End Sub

            Public Property Name As String
                Get
                    Return nameField
                End Get
                Set(value As String)
                    If Not Equals(nameField, value) Then
                        nameField = value
                        OnPropertyChanged("Name")
                    End If
                End Set
            End Property

            Public Property Established As Date
                Get
                    Return establishedField
                End Get
                Set(value As Date)
                    If establishedField <> value Then
                        establishedField = value
                        OnPropertyChanged("Established")
                    End If
                End Set
            End Property

            Public Property StadiumCapacity As Integer
                Get
                    Return stadiumCapacityField
                End Get
                Set(value As Integer)
                    If stadiumCapacityField <> value Then
                        stadiumCapacityField = value
                        OnPropertyChanged("StadiumCapacity")
                    End If
                End Set
            End Property

            Public Property Captain As Captain
                Get
                    Return captainField
                End Get
                Set(value As Captain)
                    If captainField IsNot value Then
                        captainField = value
                        OnPropertyChanged("Captain")
                    End If
                End Set
            End Property

            Public Shared Function GetClubs() As ObservableCollection(Of Club)
                Dim clubs As ObservableCollection(Of Club) = New ObservableCollection(Of Club)()

                clubs.Add(New Club("Liverpool", New DateTime(1892, 1, 1, 13, 35, 15), 45362, New Captain("Steven Gerrard", Position.MF)))
                clubs.Add(New Club("Manchester Utd.", New DateTime(1878, 1, 1, 18, 45, 25), 76212, New Captain("Wayne Rooney", Position.FW)))
                clubs.Add(New Club("Chelsea", New DateTime(1905, 1, 1, 23, 45, 35), 42055, New Captain("John Terry", Position.DF)))
                clubs.Add(New Club("Arsenal", New DateTime(1886, 1, 1, 4, 55, 45), 60355, New Captain("Mikel Arteta", Position.MF)))

                Return clubs
            End Function

            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

            Protected Overridable Sub OnPropertyChanged(args As PropertyChangedEventArgs)
                Dim handler = PropertyChangedEvent
                If handler IsNot Nothing Then
                    handler(Me, args)
                End If
            End Sub

            Private Sub OnPropertyChanged(propertyName As String)
                OnPropertyChanged(New PropertyChangedEventArgs(propertyName))
            End Sub
        End Class
        ' << radgridview-columns-how-to-create-custom-column-editor-example_1_business_object_definition-vb
    End Class

    Public Partial Class CustomCaptainEditor
        Public Sub InitializeComponent()
        End Sub
    End Class

    ' >> radgridview-columns-how-to-create-custom-column-editor-example_5_code_behind_definition_of_the_customcaptaineditor_usercontrol-vb
    Public Partial Class CustomCaptainEditor
        Inherits UserControl
        Public Shared ReadOnly CaptainNameProperty As DependencyProperty = DependencyProperty.Register("CaptainName", GetType(String), GetType(CustomCaptainEditor), New PropertyMetadata(Nothing))

        Public Shared ReadOnly CaptainPositionProperty As DependencyProperty = DependencyProperty.Register("CaptainPosition", GetType(Position), GetType(CustomCaptainEditor), New PropertyMetadata(Nothing))

        Public Sub New()
            InitializeComponent()
        End Sub

        Public Property CaptainName As String
            Get
                Return CStr(GetValue(CaptainNameProperty))
            End Get
            Set(value As String)
                SetValue(CaptainNameProperty, value)
            End Set
        End Property

        Public Property CaptainPosition As Position
            Get
                Return GetValue(CaptainPositionProperty)
            End Get
            Set(value As Position)
                SetValue(CaptainPositionProperty, value)
            End Set
        End Property

        Private positionsField As IEnumerable(Of EnumMemberViewModel)

        Public ReadOnly Property Positions As IEnumerable(Of EnumMemberViewModel)
            Get
                If positionsField Is Nothing Then
                    positionsField = EnumDataSource.FromType(GetType(Position))
                End If
                Return positionsField
            End Get
        End Property
    End Class
    ' << radgridview-columns-how-to-create-custom-column-editor-example_5_code_behind_definition_of_the_customcaptaineditor_usercontrol-vb

    ' >> radgridview-columns-how-to-create-custom-column-editor-example_6_definition_of_customcolumn_class-vb
    Public Class CustomColumn
        Inherits GridViewBoundColumnBase
        Public Overrides Function CreateCellElement(cell As GridViewCell, dataItem As Object) As FrameworkElement
            Dim tb As TextBlock = TryCast(cell.Content, TextBlock)
            If tb Is Nothing Then
                tb = New TextBlock()
                tb.SetBinding(TextBlock.TextProperty, New Binding(DataMemberBinding.Path.Path) With {
                    .Converter = New MyConverter()
                })
            End If

            Return tb
        End Function

        Public Overrides Function CreateCellEditElement(cell As GridViewCell, dataItem As Object) As FrameworkElement
            Dim editor = New CustomCaptainEditor()

            editor.SetBinding(CustomCaptainEditor.CaptainNameProperty, CreateBinding(String.Format("{0}.Name", DataMemberBinding.Path.Path)))
            editor.SetBinding(CustomCaptainEditor.CaptainPositionProperty, CreateBinding(String.Format("{0}.Position", DataMemberBinding.Path.Path)))

            Return editor
        End Function

        Private Function CreateBinding([property] As String) As Binding
            Dim binding As Binding = New Binding([property])
            binding.Mode = BindingMode.TwoWay
            binding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged

            Return binding
        End Function
    End Class
    ' << radgridview-columns-how-to-create-custom-column-editor-example_6_definition_of_customcolumn_class-vb

    ' >> radgridview-columns-how-to-create-custom-column-editor-example_7_the_myconverter_class-vb
    Public Class MyConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Dim captain = TryCast(value, Captain)
            If String.IsNullOrEmpty(captain.Name) Then
                Return String.Format("{0}", captain.Position)
            End If

            Return String.Format("{0}, {1}", captain.Name, captain.Position)
        End Function

        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Return value
        End Function
    End Class
    ' << radgridview-columns-how-to-create-custom-column-editor-example_7_the_myconverter_class-vb

    Public Class Captain
        Private v As String
        Private mF As Position

        Public Sub New(v As String, mF As Position)
            Me.v = v
            Me.mF = mF
        End Sub

        Public Property Name As String
        Public Property Position As Position

    End Class
End Namespace
