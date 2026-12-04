using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Data;
using Telerik.Windows.Controls;
using Telerik.Windows.Diagrams.Core;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class FeaturesValidation : Window
    {
        RadPropertyGrid rpg;
        public int IntProp { get; private set; }
        public string StringProp { get; private set; }
        public DateTime DateTimeProp { get; private set; }
        public FeaturesValidation()
        {
            this.InitializeComponent();
            // >> radpropertygrid-features-validation-block_8-cs
            this.rpg.PropertySetsValidationFunction = new Func<string, object, string>((s, t) =>
            {
                if (s == "Name" && t != null && t.ToString().Length < 5)
                {
                    return "Name should contain more than 5 characters!";
                }
                else
                {
                    return null;
                }
            });
            // << radpropertygrid-features-validation-block_8-cs
        }

        // >> radpropertygrid-features-validation-block_1-cs
        private void rpg_AutoGeneratingPropertyDefinition(object sender, Telerik.Windows.Controls.Data.PropertyGrid.AutoGeneratingPropertyDefinitionEventArgs e)
        {
            (e.PropertyDefinition.Binding as Binding).ValidatesOnDataErrors = true;
            (e.PropertyDefinition.Binding as Binding).NotifyOnValidationError = true;
        }
        // << radpropertygrid-features-validation-block_1-cs

        // >> radpropertygrid-features-validation-block_2-cs
        public string this[string columnName]
        {
            get
            {
                if (columnName == "IntProp")
                {
                    return this.IntProp < 100 && this.IntProp > 0 ? string.Empty : "Value should be in the range of (0, 100)";
                }
                if (columnName == "StringProp")
                {
                    return this.StringProp != null && Regex.IsMatch(this.StringProp, @"^[0-9]+[\p{L}]*") ? string.Empty : @"Value should math the regex: ^[0-9]+[\p{L}]*";
                }
                if (columnName == "DateTimeProp")
                {
                    return this.DateTimeProp.Year > 1900 ? string.Empty : "Date should be after 1/1/1900";
                }
                return string.Empty;
            }
        }
        // << radpropertygrid-features-validation-block_2-cs

        // >> radpropertygrid-features-validation-block_3-cs
        private void ValidateName()
        {
            var error = "Name must be at least 5 characters!";

            if (this.Name == null || this.Name.Length < 5)
            {
                this.AddError("Name", error);
            }
            else
            {
                this.RemoveError("Name", error);
            }
        }
        // << radpropertygrid-features-validation-block_3-cs
        private string name;
        // >> radpropertygrid-features-validation-block_4-cs
        public string Name
        {
            get { return this.name; }
            set
            {
                if (value != this.name || value == null)
                {
                    this.name = value;
                    this.OnPropertyChanged("Name");
                    this.ValidateName();
                }
            }
        }
        // << radpropertygrid-features-validation-block_4-cs

        // >> radpropertygrid-features-validation-block_5-cs
        private void rpg1_AutoGeneratingPropertyDefinition(object sender, Telerik.Windows.Controls.Data.PropertyGrid.AutoGeneratingPropertyDefinitionEventArgs e)
        {
            (e.PropertyDefinition.Binding as Binding).ValidatesOnExceptions = true;
        }
        // << radpropertygrid-features-validation-block_5-cs

        // >> radpropertygrid-features-validation-block_6-cs
        private string requiredField;
        [Required(ErrorMessage = "This field is Required.")]
        public string RequiredField
        {
            get { return requiredField; }
            set
            {
                requiredField = value;
                ValidateProperty("RequiredField", value);
                this.OnPropertyChanged("RequiredField");
            }
        }
        // << radpropertygrid-features-validation-block_6-cs

        // >> radpropertygrid-features-validation-block_7-cs
        public void ValidateProperty(string propName, object value)
        {
            var result = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            Validator.TryValidateProperty(value, new ValidationContext(this, null, null) { MemberName = propName }, result);
            if (result.Count > 0)
            {
                throw new ValidationException(result[0].ErrorMessage);
            }
        }
        // << radpropertygrid-features-validation-block_7-cs


        void OnPropertyChanged(string name)
        {

        }


        private void RemoveError(string v, string error)
        {
            throw new NotImplementedException();
        }

        private void AddError(string v, string error)
        {
            throw new NotImplementedException();
        }
    }
}