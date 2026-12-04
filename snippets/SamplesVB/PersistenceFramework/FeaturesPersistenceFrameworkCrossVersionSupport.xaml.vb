Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Globalization
Imports System.Reflection
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Persistence
Imports Telerik.Windows.Persistence.Services

Namespace WpfApplication.SamplesCS.PersistenceFramework
    Public Partial Class FeaturesPersistenceFrameworkCrossVersionSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpersistenceframework-features-persistence-framework-cross-version-support-block_1-vb
            Dim manager As PersistenceManager = New PersistenceManager()
            manager.AllowCrossVersion = True
            ' << radpersistenceframework-features-persistence-framework-cross-version-support-block_1-vb
        End Sub



        ' >> radpersistenceframework-features-persistence-framework-cross-version-support-block_2-vb
        Private Sub SubscribeToTypeRestored()
            Dim manager As PersistenceManager = New PersistenceManager()
            AddHandler manager.TypeRestored, AddressOf OnPresistenceManagerTypeRestored
        End Sub

        Private Sub OnPresistenceManagerTypeRestored(sender As Object, e As Events.TypeRestoredEventArgs)
            If e.Type Is Nothing Then
                Dim assemblyName = e.AssemblyQualifiedName.Substring(0, e.AssemblyQualifiedName.IndexOf(", Version"))
                e.Type = Type.GetType(assemblyName)
            End If
        End Sub
        ' << radpersistenceframework-features-persistence-framework-cross-version-support-block_2-vb

    End Class

    Friend Class WrapperClass66
        ' >> radpersistenceframework-features-persistence-framework-custom-property-provider-block_6-vb
        Public Class PropertyValidatorProvider
            Implements IPropertyValidatorProvider
            Public Function IsValid(propertyName As String, propertyType As Type, context As Object, value As Object) As Boolean Implements IPropertyValidatorProvider.IsValid
                Return True
            End Function
        End Class
        ' << radpersistenceframework-features-persistence-framework-custom-property-provider-block_6-vb


        ' >> radpersistenceframework-features-persistence-framework-custom-property-provider-block_2-vb
        Public Class SampleCustomPropertyProvider
            Implements ICustomPropertyProvider
            Public Function GetCustomProperties() As CustomPropertyInfo() Implements ICustomPropertyProvider.GetCustomProperties
                ' Create an array of CustomPropertyInfo objects to describe which properties should be persisted 
                'Add CustomPropertyInfo objects
                Return New CustomPropertyInfo() {}
            End Function

            Public Sub InitializeObject(context As Object) Implements ICustomPropertyProvider.InitializeObject
                'Set the persisted component in a state such that it is ready to take the persisted settings
            End Sub

            Public Function InitializeValue(customPropertyInfo As CustomPropertyInfo, context As Object) As Object Implements ICustomPropertyProvider.InitializeValue
                Return Nothing
                'Return a default value for the properties which the PersistenceFramework failed to restore
            End Function

            Public Function ProvideValue(customPropertyInfo As CustomPropertyInfo, context As Object) As Object Implements ICustomPropertyProvider.ProvideValue
                Return Nothing
                'Implement a logic that returns an object describing a property. 
                'Note that this event is fired once for each property from the array returned by the GetCustomProperties() method. 
                'Therefore you need to implement a logic that returns a separate object for each property.
            End Function

            Public Sub RestoreValue(customPropertyInfo As CustomPropertyInfo, context As Object, value As Object) Implements ICustomPropertyProvider.RestoreValue
                'Use the value argument to get the persisted settings.
                'Apply these settings on the context object as it represents the persisted component
            End Sub
        End Class
        ' << radpersistenceframework-features-persistence-framework-custom-property-provider-block_2-vb



        ' >> radpersistenceframework-features-persistence-framework-custom-property-provider-block_4-vb
        Public Class CustomAttachedProvider
            Implements IAttachedPropertyProvider
            Public Function GetAttachedPropertyTypeProviders() As Type() Implements IAttachedPropertyProvider.GetAttachedPropertyTypeProviders
                Return New Type() {}
            End Function
        End Class
        ' << radpersistenceframework-features-persistence-framework-custom-property-provider-block_4-vb

        ' >> radpersistenceframework-features-persistence-framework-custom-property-provider-block_5-vb
        Public Class CustomPropertyProvider
            Implements IPropertyProvider
            Public Function GetProperties() As PropertyInfo() Implements IPropertyProvider.GetProperties
                Dim properties As List(Of PropertyInfo) = New List(Of PropertyInfo)()
                Dim allProperties = GetType(RadGridView).GetProperties()
                For Each item In allProperties
                    If Equals(item.Name, "Width") OrElse Equals(item.Name, "Height") Then
                        properties.Add(item)
                    End If
                Next
                Return properties.ToArray()
            End Function
        End Class
        ' << radpersistenceframework-features-persistence-framework-custom-property-provider-block_5-vb



        ' >> radpersistenceframework-features-persistence-framework-custom-property-provider-block_7-vb
        Public Class TypeProvider
            Implements ITypeConverterProvider
            Public Function GetTypeConverterType() As Type Implements ITypeConverterProvider.GetTypeConverterType
                Return GetType(CustomTypeConverter)
            End Function
        End Class
        Public Class CustomTypeConverter
            Inherits TypeConverter
            Public Overrides Function CanConvertFrom(context As ITypeDescriptorContext, sourceType As Type) As Boolean
                Return MyBase.CanConvertFrom(context, sourceType)
            End Function
            Public Overrides Function ConvertFrom(context As ITypeDescriptorContext, culture As CultureInfo, value As Object) As Object
                Return MyBase.ConvertFrom(context, culture, value)
            End Function
            Public Overrides Function CanConvertTo(context As ITypeDescriptorContext, destinationType As Type) As Boolean
                Return MyBase.CanConvertTo(context, destinationType)
            End Function
            Public Overrides Function ConvertTo(context As ITypeDescriptorContext, culture As CultureInfo, value As Object, destinationType As Type) As Object
                Return MyBase.ConvertTo(context, culture, value, destinationType)
            End Function
        End Class
        ' << radpersistenceframework-features-persistence-framework-custom-property-provider-block_7-vb
    End Class
End Namespace
