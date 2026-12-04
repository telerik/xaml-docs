'using Telerik.Windows.Controls;
Imports System
Imports System.ComponentModel
Imports System.Globalization
Imports System.Windows

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class FeaturesTypeconverterSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpropertygrid-features-typeconverter-support-block_1-vb
        Public Class Club
            Private nameField As String
            Private captainField As Player

            Public Property Name As String
                Get
                    Return nameField
                End Get
                Set(value As String)
                    If Not Equals(value, nameField) Then
                        nameField = value
                    End If
                End Set
            End Property

            <TypeConverter(GetType(PlayerTypeConverter))>
            Public Property Captain As Player
                Get
                    Return captainField
                End Get
                Set(value As Player)
                    captainField = value
                End Set
            End Property


            Public Sub New()

            End Sub

            Public Sub New(name As String, captain As Player)
                nameField = name
                captainField = captain
            End Sub
        End Class

        Public Class Player
            Private nameField As String
            Private heightField As Double

            Public Property Name As String
                Get
                    Return nameField
                End Get
                Set(value As String)
                    If Not Equals(value, nameField) Then
                        nameField = value
                    End If
                End Set
            End Property

            Public Property Height As Double
                Get
                    Return heightField
                End Get
                Set(value As Double)
                    If value <> heightField Then
                        heightField = value
                    End If
                End Set
            End Property

            Public Sub New()

            End Sub

            Public Sub New(name As String, height As Double)
                nameField = name
                heightField = height
            End Sub
        End Class
        ' << radpropertygrid-features-typeconverter-support-block_1-vb

        ' >> radpropertygrid-features-typeconverter-support-block_2-vb
        Public Class PlayerTypeConverter
            Inherits TypeConverter
            Public Overrides Function GetStandardValuesSupported(context As ITypeDescriptorContext) As Boolean
                Return True
            End Function

            Public Overrides Function GetStandardValuesExclusive(context As ITypeDescriptorContext) As Boolean
                Return True
            End Function

            Public Overrides Function GetStandardValues(context As ITypeDescriptorContext) As StandardValuesCollection

                Return New StandardValuesCollection(New String() {"Mark Wright", "Ian Rush", "John Barnes", "Paul Ince", "Jamie Redknapp", "Sami Hyypia", "Steven Gerrard ", "Jordan Henderson"})
            End Function
        End Class
        ' << radpropertygrid-features-typeconverter-support-block_2-vb

        ' >> radpropertygrid-features-typeconverter-support-block_3-vb
        Public Class PlayerTypeConverter1
            Inherits TypeConverter
            Private Const inchesToCentimetres As Double = 2.54
            Private Const centimetresToInches As Double = 0.3937008

            Public Overrides Function CanConvertFrom(context As ITypeDescriptorContext, sourceType As Type) As Boolean
                If sourceType Is GetType(String) Then
                    Return True
                End If

                Return MyBase.CanConvertFrom(context, sourceType)
            End Function

            Public Overrides Function CanConvertTo(context As ITypeDescriptorContext, destinationType As Type) As Boolean
                If destinationType Is GetType(String) Then
                    Return True
                End If

                Return MyBase.CanConvertTo(context, destinationType)
            End Function

            Public Overrides Function ConvertFrom(context As ITypeDescriptorContext, culture As CultureInfo, value As Object) As Object
                If Not (TypeOf value Is String) Then
                    Return MyBase.ConvertFrom(context, culture, value)
                End If

                Dim val = CStr(value)

                Dim measure As String = val.Substring(val.Length - 2, 2).ToLower()
                Dim dispValue = val.Substring(0, val.Length - 2)
                Dim disp = Double.Parse(dispValue)

                If Equals(measure.ToLower(), "ft") Then
                    Return disp
                Else
                    Return disp * centimetresToInches
                End If
            End Function

            Public Overrides Function ConvertTo(context As ITypeDescriptorContext, culture As CultureInfo, value As Object, destinationType As Type) As Object
                If Not destinationType Is GetType(String) Then
                    Return MyBase.ConvertTo(context, culture, value, destinationType)
                End If

                Dim regionInfo As RegionInfo = New RegionInfo(culture.LCID)
                Dim metric = regionInfo.IsMetric

                If metric Then
                    Return String.Format("{0:F0}cm", TryCast(value, Player).Height)
                Else
                    Dim inches As Double = TryCast(value, Player).Height * inchesToCentimetres

                    Return String.Format("{0:F0}ft", inches)
                End If
            End Function
        End Class
        ' << radpropertygrid-features-typeconverter-support-block_3-vb

    End Class
End Namespace
