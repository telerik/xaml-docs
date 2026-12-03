using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Persistence;
using Telerik.Windows.Persistence.Services;
using Telerik.Windows.Persistence.Storage;

namespace WpfApplication.SamplesCS.PersistenceFramework
{
    public partial class FeaturesPersistenceFrameworkCrossVersionSupport : Window
    {
        public FeaturesPersistenceFrameworkCrossVersionSupport()
        {
            this.InitializeComponent();
            // >> radpersistenceframework-features-persistence-framework-cross-version-support-block_1-cs
            PersistenceManager manager = new PersistenceManager();
            manager.AllowCrossVersion = true;
            // << radpersistenceframework-features-persistence-framework-cross-version-support-block_1-cs
        }



        // >> radpersistenceframework-features-persistence-framework-cross-version-support-block_2-cs
        private void SubscribeToTypeRestored()
        {
            PersistenceManager manager = new PersistenceManager();
            manager.TypeRestored += OnPresistenceManagerTypeRestored;
        }

        private void OnPresistenceManagerTypeRestored(object sender, Telerik.Windows.Persistence.Events.TypeRestoredEventArgs e)
        {
            if (e.Type == null)
            {
                var assemblyName = e.AssemblyQualifiedName.Substring(0, e.AssemblyQualifiedName.IndexOf(", Version"));
                e.Type = Type.GetType(assemblyName);
            }
        }
        // << radpersistenceframework-features-persistence-framework-cross-version-support-block_2-cs

    }

    class WrapperClass66
    {
        // >> radpersistenceframework-features-persistence-framework-custom-property-provider-block_6-cs
        public class PropertyValidatorProvider : IPropertyValidatorProvider
        {
            public bool IsValid(string propertyName, Type propertyType, object context, object value)
            {
                return true;
            }
        }
        // << radpersistenceframework-features-persistence-framework-custom-property-provider-block_6-cs


        // >> radpersistenceframework-features-persistence-framework-custom-property-provider-block_2-cs
        public class SampleCustomPropertyProvider : ICustomPropertyProvider
        {
            public CustomPropertyInfo[] GetCustomProperties()
            {
                // Create an array of CustomPropertyInfo objects to describe which properties should be persisted 
                return new CustomPropertyInfo[]
                {
                    //Add CustomPropertyInfo objects
                };
            }

            public void InitializeObject(object context)
            {
                //Set the persisted component in a state such that it is ready to take the persisted settings
            }

            public object InitializeValue(CustomPropertyInfo customPropertyInfo, object context)
            {
                return null;
                //Return a default value for the properties which the PersistenceFramework failed to restore
            }

            public object ProvideValue(CustomPropertyInfo customPropertyInfo, object context)
            {
                return null;
                //Implement a logic that returns an object describing a property. 
                //Note that this event is fired once for each property from the array returned by the GetCustomProperties() method. 
                //Therefore you need to implement a logic that returns a separate object for each property.
            }

            public void RestoreValue(CustomPropertyInfo customPropertyInfo, object context, object value)
            {
                //Use the value argument to get the persisted settings.
                //Apply these settings on the context object as it represents the persisted component
            }
        }
        // << radpersistenceframework-features-persistence-framework-custom-property-provider-block_2-cs



        // >> radpersistenceframework-features-persistence-framework-custom-property-provider-block_4-cs
        public class CustomAttachedProvider : IAttachedPropertyProvider
        {
            public Type[] GetAttachedPropertyTypeProviders()
            {
                return new Type[]
                {
                };
            }
        }
        // << radpersistenceframework-features-persistence-framework-custom-property-provider-block_4-cs

        // >> radpersistenceframework-features-persistence-framework-custom-property-provider-block_5-cs
        public class CustomPropertyProvider : IPropertyProvider
        {
            public PropertyInfo[] GetProperties()
            {
                List<PropertyInfo> properties = new List<PropertyInfo>();
                var allProperties = typeof(RadGridView).GetProperties();
                foreach (PropertyInfo item in allProperties)
                {
                    if (item.Name == "Width" || item.Name == "Height")
                    {
                        properties.Add(item);
                    }
                }
                return properties.ToArray();
            }
        }
        // << radpersistenceframework-features-persistence-framework-custom-property-provider-block_5-cs



        // >> radpersistenceframework-features-persistence-framework-custom-property-provider-block_7-cs
        public class TypeProvider : ITypeConverterProvider
        {
            public Type GetTypeConverterType()
            {
                return typeof(CustomTypeConverter);
            }
        }
        public class CustomTypeConverter : TypeConverter
        {
            public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
            {
                return base.CanConvertFrom(context, sourceType);
            }
            public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
            {
                return base.ConvertFrom(context, culture, value);
            }
            public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
            {
                return base.CanConvertTo(context, destinationType);
            }
            public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
            {
                return base.ConvertTo(context, culture, value, destinationType);
            }
        }
        // << radpersistenceframework-features-persistence-framework-custom-property-provider-block_7-cs
    }
}