Imports System
Imports System.ComponentModel
Imports System.Windows
Imports WpfApplication.SamplesCS.GridView.FilteringHowToHowtoFilterACustomType

Namespace FilteringHowToFilterACustomType.DummyNamespace1
    Public Interface IEquatable(Of Person)
    End Interface

    ' >> radgridview-filtering-how-to-howto-filter-a-custom-type-example_6_adding_the_typeconverter_attribute-vb
    <TypeConverter(GetType(PersonConverter))>
    Public Class Person
        Implements IEquatable(Of Person)
        ' ...
    End Class
    ' << radgridview-filtering-how-to-howto-filter-a-custom-type-example_6_adding_the_typeconverter_attribute-vb
End Namespace

Namespace FilteringHowToFilterACustomType.DummyNamespace2
    ' >> radgridview-filtering-how-to-howto-filter-a-custom-type-example_1_the_person_class-vb
    Public Class Person
        Private ReadOnly nameField As String
        Private ageField As Integer

        Public ReadOnly Property Name As String
            Get
                Return nameField
            End Get
        End Property

        Public Property Age As Integer
            Get
                Return ageField
            End Get
            Set(value As Integer)
                ageField = value
            End Set
        End Property

        Public Sub New(name As String)
            nameField = name
        End Sub
    End Class
    ' << radgridview-filtering-how-to-howto-filter-a-custom-type-example_1_the_person_class-vb
End Namespace

Namespace FilteringHowToFilterACustomType.DummyNamespace3
    Public Class Person
        Implements IEquatable(Of Person)
        Private ReadOnly nameField As String
        Private ageField As Integer

        Public ReadOnly Property Name As String
            Get
                Return nameField
            End Get
        End Property

        Public Property Age As Integer
            Get
                Return ageField
            End Get
            Set(value As Integer)
                ageField = value
            End Set
        End Property

        ' >> radgridview-filtering-how-to-howto-filter-a-custom-type-example_7_comparison_operators_override-vb
        Public Shared Operator <(left As Person, right As Person) As Boolean
            Return left.Age < right.Age
        End Operator

        Public Shared Operator <=(left As Person, right As Person) As Boolean
            Return left.Age <= right.Age
        End Operator

        Public Shared Operator >(left As Person, right As Person) As Boolean
            Return left.Age > right.Age
        End Operator

        Public Shared Operator >=(left As Person, right As Person) As Boolean
            Return left.Age >= right.Age
        End Operator
        ' << radgridview-filtering-how-to-howto-filter-a-custom-type-example_7_comparison_operators_override-vb

        ' >> radgridview-filtering-how-to-howto-filter-a-custom-type-example_3_equals_and_gethashcode_overrides-vb
        Public Overrides Function Equals(obj As Object) As Boolean
            Return CType(Me, IEquatable(Of Person)).Equals(TryCast(obj, Person))
        End Function

        Public Overrides Function GetHashCode() As Integer
            Return Name.GetHashCode() Xor Age.GetHashCode()
        End Function
        ' << radgridview-filtering-how-to-howto-filter-a-custom-type-example_3_equals_and_gethashcode_overrides-vb

        ' >> radgridview-filtering-how-to-howto-filter-a-custom-type-example_4_tostring_override-vb
        Public Overrides Function ToString() As String
            Return Name
        End Function

        Public Overloads Function Equals(other As Person) As Boolean Implements IEquatable(Of Person).Equals
            If other Is Nothing Then
                Return False
            End If

            Return StringComparer.Ordinal.Equals(Name, other.Name)
        End Function
        ' << radgridview-filtering-how-to-howto-filter-a-custom-type-example_4_tostring_override-vb
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringHowToHowtoFilterACustomType
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-filtering-how-to-howto-filter-a-custom-type-example_2_iequatable_implementation-vb
        Public Class Person
            Implements IEquatable(Of Person)
            Private ReadOnly nameField As String
            Private ageField As Integer

            Public ReadOnly Property Name As String
                Get
                    Return nameField
                End Get
            End Property

            Public Property Age As Integer
                Get
                    Return ageField
                End Get
                Set(value As Integer)
                    ageField = value
                End Set
            End Property

            Public Sub New(name As String)
                nameField = name
            End Sub

            Private Function Equals(other As Person) As Boolean Implements IEquatable(Of Person).Equals
                If other Is Nothing Then
                    Return False
                End If

                Return StringComparer.Ordinal.Equals(Name, other.Name)
            End Function
        End Class
        ' << radgridview-filtering-how-to-howto-filter-a-custom-type-example_2_iequatable_implementation-vb


        ' >> radgridview-filtering-how-to-howto-filter-a-custom-type-example_5_custom_typeconverter-vb
        Public Class PersonConverter
            Inherits TypeConverter
            Public Overrides Function CanConvertFrom(context As ITypeDescriptorContext, sourceType As Type) As Boolean
                If sourceType Is GetType(String) Then
                    Return True
                End If

                Return MyBase.CanConvertFrom(context, sourceType)
            End Function

            Public Overrides Function ConvertFrom(context As ITypeDescriptorContext, culture As CultureInfo, value As Object) As Object
                Dim stringValue = TryCast(value, String)
                If Not Equals(stringValue, Nothing) Then
                    Return New Person(stringValue)
                End If

                Return MyBase.ConvertFrom(context, culture, value)
            End Function

            Public Overrides Function CanConvertTo(context As ITypeDescriptorContext, destinationType As Type) As Boolean
                If destinationType Is GetType(String) Then
                    Return True
                End If

                Return MyBase.CanConvertTo(context, destinationType)
            End Function

            Public Overrides Function ConvertTo(context As ITypeDescriptorContext, culture As CultureInfo, value As Object, destinationType As Type) As Object
                If destinationType Is GetType(String) Then
                    Return CType(value, Person).ToString()
                End If

                Return MyBase.ConvertTo(context, culture, value, destinationType)
            End Function
        End Class
        ' << radgridview-filtering-how-to-howto-filter-a-custom-type-example_5_custom_typeconverter-vb
    End Class
End Namespace
