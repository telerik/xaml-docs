Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.ComponentModel
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.Data.PropertyGrid

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Enum Position
        GK
        DF
        MF
        FW
    End Enum

    Public Class PhoneEditorControl
        Inherits UserControl
    End Class

    Public Partial Class FeaturesEditorAttribute
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpropertygrid-features-editor-attribute-block_2-vb
        Private captainField As Player
        Public ReadOnly Property Captain As Player
            Get
                If captainField Is Nothing Then
                    captainField = New Player("Pepe Reina", 25, Position.GK, "Spain") With {
                        .PhoneNumber = New PhoneNumber() With {
                            .CountryCode = "359",
                            .RegionCode = "885",
                            .Number = "434343"
                        }
                    }
                End If
                Return captainField
            End Get
        End Property
        ' << radpropertygrid-features-editor-attribute-block_2-vb

        Private Class PhoneNumberEditorExample1
            Private Sub OnPropertyChanged(propertyName As String)
            End Sub

            ' >> radpropertygrid-features-editor-attribute-block_3-vb
            Private phoneNumberField As PhoneNumber
            <Data.PropertyGrid.Editor(GetType(PhoneEditorControl))>
            Public Property PhoneNumber As PhoneNumber
                Get
                    Return phoneNumberField
                End Get
                Set(value As PhoneNumber)
                    If phoneNumberField IsNot value Then
                        phoneNumberField = value
                        OnPropertyChanged("PhoneNumber")
                    End If
                End Set
            End Property
            ' << radpropertygrid-features-editor-attribute-block_3-vb
        End Class

        Private Class PhoneNumberEditorExample2
            Private Sub OnPropertyChanged(propertyName As String)
            End Sub

            ' >> radpropertygrid-features-editor-attribute-block_4-vb
            Private phoneNumberField As PhoneNumber
            <Data.PropertyGrid.Editor("EditorAttribute.PhoneEditorControl", "..\..\bin\Debug\PhoneEditor.dll")>
            Public Property PhoneNumber As PhoneNumber
                Get
                    Return phoneNumberField
                End Get
                Set(value As PhoneNumber)
                    If phoneNumberField IsNot value Then
                        phoneNumberField = value
                        OnPropertyChanged("PhoneNumber")
                    End If
                End Set
            End Property
            ' << radpropertygrid-features-editor-attribute-block_4-vb
        End Class

        Private Class PhoneNumberEditorExample3
            Private Sub OnPropertyChanged(propertyName As String)
            End Sub

            ' >> radpropertygrid-features-editor-attribute-block_5-vb
            Private phoneNumberField As PhoneNumber
            <Data.PropertyGrid.Editor(GetType(PhoneEditorControl), EditorStyle.DropDown)>
            Public Property PhoneNumber As PhoneNumber
                Get
                    Return phoneNumberField
                End Get
                Set(value As PhoneNumber)
                    If phoneNumberField IsNot value Then
                        phoneNumberField = value
                        OnPropertyChanged("PhoneNumber")
                    End If
                End Set
            End Property
            ' << radpropertygrid-features-editor-attribute-block_5-vb
        End Class

        Private Class PhoneNumberEditorExample4
            Private Sub OnPropertyChanged(propertyName As String)
            End Sub

            ' >> radpropertygrid-features-editor-attribute-block_6-vb
            Private phoneNumberField As PhoneNumber
            <Data.PropertyGrid.Editor("EditorAttribute.PhoneEditorControl", "..\..\bin\Debug\PhoneEditor.dll", EditorStyle.Modal)>
            Public Property PhoneNumber As PhoneNumber
                Get
                    Return phoneNumberField
                End Get
                Set(value As PhoneNumber)
                    If phoneNumberField IsNot value Then
                        phoneNumberField = value
                        OnPropertyChanged("PhoneNumber")
                    End If
                End Set
            End Property
            ' << radpropertygrid-features-editor-attribute-block_6-vb
        End Class

        Private Class NumberEditorExample1
            Private Sub OnPropertyChanged(propertyName As String)
            End Sub

            ' >> radpropertygrid-features-editor-attribute-block_7-vb
            Private numberField As Integer
            <Data.PropertyGrid.Editor(GetType(RadNumericUpDown), "Value")>
            Public Property Number As Integer
                Get
                    Return numberField
                End Get
                Set(value As Integer)
                    If value <> numberField Then
                        numberField = value
                        OnPropertyChanged("Number")
                    End If
                End Set
            End Property
            ' << radpropertygrid-features-editor-attribute-block_7-vb
        End Class

        Private Class NumberEditorExample2
            Private Sub OnPropertyChanged(propertyName As String)
            End Sub

            ' >> radpropertygrid-features-editor-attribute-block_8-vb
            Private numberField As Integer
            <Data.PropertyGrid.Editor("Telerik.Windows.Controls.RadNumericUpDown", "..\..\bin\Debug\Telerik.Windows.Controls.Input.dll", "Value")>
            Public Property Number As Integer
                Get
                    Return numberField
                End Get
                Set(value As Integer)
                    If value <> numberField Then
                        numberField = value
                        OnPropertyChanged("Number")
                    End If
                End Set
            End Property
            ' << radpropertygrid-features-editor-attribute-block_8-vb
        End Class

        Private Class NameEditorExample1
            Private Sub OnPropertyChanged(propertyName As String)
            End Sub

            ' >> radpropertygrid-features-editor-attribute-block_9-vb
            Private nameField As String
            <Data.PropertyGrid.Editor(GetType(TextBox), "Text", EditorStyle.Modal)>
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
            ' << radpropertygrid-features-editor-attribute-block_9-vb
        End Class

        Private Class NameEditorExample2
            Private Sub OnPropertyChanged(propertyName As String)
            End Sub

            ' >> radpropertygrid-features-editor-attribute-block_10-vb
            Private nameField As String
            <Data.PropertyGrid.Editor("System.Windows.Controls.TextBox", "C:\Program Files(x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.0\Profile\Client\PresentationFramework.dll", "Text", EditorStyle.Modal)>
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
            ' << radpropertygrid-features-editor-attribute-block_10-vb
        End Class

        ' >> radpropertygrid-features-editor-attribute-block_12-vb
        Public Class PhoneNumber
            Implements INotifyPropertyChanged
            Private countryCodeField As String
            Public Property CountryCode As String
                Get
                    Return countryCodeField
                End Get
                Set(value As String)
                    If Not Equals(countryCodeField, value) Then
                        countryCodeField = value
                        OnPropertyChanged("CountryCode")
                    End If
                End Set
            End Property

            Private numberField As String
            Public Property Number As String
                Get
                    Return numberField
                End Get
                Set(value As String)
                    If Not Equals(numberField, value) Then
                        numberField = value
                        OnPropertyChanged("Number")
                    End If
                End Set
            End Property

            Private regionCodeField As String
            Public Property RegionCode As String
                Get
                    Return regionCodeField
                End Get
                Set(value As String)
                    If Not Equals(regionCodeField, value) Then
                        regionCodeField = value
                        OnPropertyChanged("RegionCode")
                    End If
                End Set
            End Property

            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

            Private Sub OnPropertyChanged(propertyName As String)
                RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
            End Sub
        End Class
        ' << radpropertygrid-features-editor-attribute-block_12-vb

        ' >> radpropertygrid-features-editor-attribute-block_13-vb
        Public Class Player
            Implements INotifyPropertyChanged
            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

            Private nameField As String
            Private numberField As Integer
            Private positionField As Position
            Private countryField As String
            Private phoneNumberField As PhoneNumber

            <Data.PropertyGrid.Editor(GetType(TextBox), "Text", EditorStyle.Modal)>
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

            <Data.PropertyGrid.Editor(GetType(RadNumericUpDown), "Value")>
            Public Property Number As Integer
                Get
                    Return numberField
                End Get
                Set(value As Integer)
                    If value <> numberField Then
                        numberField = value
                        OnPropertyChanged("Number")
                    End If
                End Set
            End Property

            Public Property Position As Position
                Get
                    Return positionField
                End Get
                Set(value As Position)
                    If value <> positionField Then
                        positionField = value
                        OnPropertyChanged("Position")
                    End If
                End Set
            End Property

            <Data.PropertyGrid.Editor(GetType(PhoneEditorControl), EditorStyle.DropDown)>
            Public Property PhoneNumber As PhoneNumber
                Get
                    Return phoneNumberField
                End Get
                Set(value As PhoneNumber)
                    If phoneNumberField IsNot value Then
                        phoneNumberField = value
                        OnPropertyChanged("PhoneNumber")
                    End If
                End Set
            End Property

            Public Property Country As String
                Get
                    Return countryField
                End Get
                Set(value As String)
                    If Not Equals(value, countryField) Then
                        countryField = value
                        OnPropertyChanged("Country")
                    End If
                End Set
            End Property

            Public Sub New()

            End Sub

            Public Sub New(name As String, number As Integer, position As Position, country As String)
                nameField = name
                numberField = number
                positionField = position
                countryField = country
            End Sub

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
        ' << radpropertygrid-features-editor-attribute-block_13-vb

    End Class
End Namespace
