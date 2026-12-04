using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.Generic;
using System.Windows.Data;
using Telerik.Windows.Controls.GridView;
using System.Windows.Controls;
using System.Windows.Media;
using System.Linq;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ManagingDataHowToHowtoCreateCustomEditor : Window
    {
        public ManagingDataHowToHowtoCreateCustomEditor()
        {
            this.InitializeComponent();
        }


        public class DummyGridViewColumn : GridViewDataColumn
        {
            // >> radgridview-managing-data-how-to-howto-create-custom-editor-example_9_overriding_the_updatesourcewitheditorvalue_method-cs
            public override IList<string> UpdateSourceWithEditorValue(GridViewCell gridViewCell)
            {
                List<String> errors = new List<String>();
                RadColorPicker editor = gridViewCell.GetEditingElement() as RadColorPicker;
                BindingExpression bindingExpression = editor.ReadLocalValue(RadColorPicker.SelectedColorProperty) as BindingExpression;
                if (bindingExpression != null)
                {
                    bindingExpression.UpdateSource();
                    foreach (ValidationError error in Validation.GetErrors(editor))
                    {
                        errors.Add(error.ErrorContent.ToString());
                    }
                }
                return errors.ToList();
            }
            // << radgridview-managing-data-how-to-howto-create-custom-editor-example_9_overriding_the_updatesourcewitheditorvalue_method-cs

            // >> radgridview-managing-data-how-to-howto-create-custom-editor-example_10_overriding_the_getnewvaluefromeditor_method-cs
            public override object GetNewValueFromEditor(object editor)
            {
                RadColorPicker colorPicker = editor as RadColorPicker;
                if (colorPicker != null)
                {
                    return colorPicker.SelectedColor;
                }
                else
                {
                    return null;
                }
            }
            // << radgridview-managing-data-how-to-howto-create-custom-editor-example_10_overriding_the_getnewvaluefromeditor_method-cs
            // >> radgridview-managing-data-how-to-howto-create-custom-editor-example_4_overriding_the_createcelleditelement_method-cs
            public override FrameworkElement CreateCellEditElement(GridViewCell cell, object dataItem)
            {                
                var cellEditElement = new RadColorPicker();

                this.BindingTarget = RadColorPicker.SelectedColorProperty;

                cellEditElement.MainPalette = this.MainPalette;

                Binding valueBinding = this.CreateValueBinding();

                cellEditElement.SetBinding(RadColorPicker.SelectedColorProperty, valueBinding);

                return cellEditElement as FrameworkElement;
            }
            // << radgridview-managing-data-how-to-howto-create-custom-editor-example_4_overriding_the_createcelleditelement_method-cs

            // >> radgridview-managing-data-how-to-howto-create-custom-editor-example_5_the_createvaluebinding_method-cs
            private Binding CreateValueBinding()
            {
                Binding valueBinding = new Binding();
                valueBinding.Mode = BindingMode.TwoWay;
                valueBinding.NotifyOnValidationError = true;
                valueBinding.ValidatesOnExceptions = true;
                valueBinding.UpdateSourceTrigger = UpdateSourceTrigger.Explicit;
                valueBinding.Path = new PropertyPath(this.DataMemberBinding.Path.Path);
                return valueBinding;
            }
            // << radgridview-managing-data-how-to-howto-create-custom-editor-example_5_the_createvaluebinding_method-cs

            // >> radgridview-managing-data-how-to-howto-create-custom-editor-example_6_overriding_the_copypropertiesfrom_method-cs
            public override void CopyPropertiesFrom(Telerik.Windows.Controls.GridViewColumn source)
            {
                base.CopyPropertiesFrom(source);
                var radColorPickerColumn = source as RadColorPickerColumn;
                if (radColorPickerColumn != null)
                {
                    this.MainPalette = radColorPickerColumn.MainPalette;
                }
            }

            public ColorPreset MainPalette
            {
                get
                {
                    return (ColorPreset)GetValue(MainPaletteProperty);
                }
                set
                {
                    SetValue(MainPaletteProperty, value);
                }
            }

            public static readonly DependencyProperty MainPaletteProperty = DependencyProperty.Register("MainPalette",
                typeof(ColorPreset),
                typeof(RadColorPickerColumn),
                new PropertyMetadata(null));
            // << radgridview-managing-data-how-to-howto-create-custom-editor-example_6_overriding_the_copypropertiesfrom_method-cs

        }

        // >> radgridview-managing-data-how-to-howto-create-custom-editor-example_7_the_final_radcolorpickercolumn_class-cs
        public class RadColorPickerColumn : GridViewBoundColumnBase
        {
            public override FrameworkElement CreateCellElement(GridViewCell cell, object dataItem)
            {
                Border cellElement = new Border();
                var valueBinding = new System.Windows.Data.Binding(this.DataMemberBinding.Path.Path)
                {
                    Mode = BindingMode.OneTime,
                    Converter = new ColorToBrushConverter()
                };
                cellElement.SetBinding(Border.BackgroundProperty, valueBinding);
                cellElement.Width = 45;
                cellElement.Height = 20;
                cellElement.CornerRadius = new CornerRadius(5);
                return cellElement;
            }
            public override FrameworkElement CreateCellEditElement(GridViewCell cell, object dataItem)
            {
                var cellEditElement = new RadColorPicker();
                this.BindingTarget = RadColorPicker.SelectedColorProperty;
                cellEditElement.MainPalette = this.MainPalette;
                System.Windows.Data.Binding valueBinding = this.CreateValueBinding();
                cellEditElement.SetBinding(RadColorPicker.SelectedColorProperty, valueBinding);
                return cellEditElement as FrameworkElement;
            }
            private System.Windows.Data.Binding CreateValueBinding()
            {
                System.Windows.Data.Binding valueBinding = new System.Windows.Data.Binding();
                valueBinding.Mode = BindingMode.TwoWay;
                valueBinding.NotifyOnValidationError = true;
                valueBinding.ValidatesOnExceptions = true;
                valueBinding.UpdateSourceTrigger = UpdateSourceTrigger.Explicit;
                valueBinding.Path = new PropertyPath(this.DataMemberBinding.Path.Path);
                return valueBinding;
            }
            public override void CopyPropertiesFrom(Telerik.Windows.Controls.GridViewColumn source)
            {
                base.CopyPropertiesFrom(source);
                var radColorPickerColumn = source as RadColorPickerColumn;
                if (radColorPickerColumn != null)
                {
                    this.MainPalette = radColorPickerColumn.MainPalette;
                }
            }
            public ColorPreset MainPalette
            {
                get
                {
                    return (ColorPreset)GetValue(MainPaletteProperty);
                }
                set
                {
                    SetValue(MainPaletteProperty, value);
                }
            }
            public static readonly DependencyProperty MainPaletteProperty = DependencyProperty.Register("MainPalette",
                typeof(ColorPreset),
                typeof(RadColorPickerColumn),
                new PropertyMetadata(null));
        }
        // << radgridview-managing-data-how-to-howto-create-custom-editor-example_7_the_final_radcolorpickercolumn_class-cs        
    }

    namespace DummyNamespace1
    {
        // >> radgridview-managing-data-how-to-howto-create-custom-editor-example_1_creating_the_radcolorpickercolumn_class-cs
        public class RadColorPickerColumn : GridViewBoundColumnBase
        {
        }
        // << radgridview-managing-data-how-to-howto-create-custom-editor-example_1_creating_the_radcolorpickercolumn_class-cs
    }

    // >> radgridview-managing-data-how-to-howto-create-custom-editor-example_2_overriding_the_createcellelement_method-cs
    public class RadColorPickerColumn : GridViewBoundColumnBase
    {
        public override FrameworkElement CreateCellElement(GridViewCell cell, object dataItem)
        {
            Border cellElement = cell.Content as Border;
            if (cellElement == null)
            {
                cellElement = new Border();
            }
            var valueBinding = new System.Windows.Data.Binding(this.DataMemberBinding.Path.Path)
            {
                Mode = BindingMode.OneTime,
                Converter = new ColorToBrushConverter()
            };
            cellElement.SetBinding(Border.BackgroundProperty, valueBinding);
            cellElement.Width = 45;
            cellElement.Height = 20;
            cellElement.CornerRadius = new CornerRadius(5);
            return cellElement;
        }

        public ColorPreset MainPalette
        {
            get
            {
                return (ColorPreset)GetValue(MainPaletteProperty);
            }
            set
            {
                SetValue(MainPaletteProperty, value);
            }
        }

        public static readonly DependencyProperty MainPaletteProperty = DependencyProperty.Register("MainPalette",
            typeof(ColorPreset),
            typeof(RadColorPickerColumn),
            new PropertyMetadata(null));
    }
    // << radgridview-managing-data-how-to-howto-create-custom-editor-example_2_overriding_the_createcellelement_method-cs

    // >> radgridview-managing-data-how-to-howto-create-custom-editor-example_3_the_colortobrushconverter_class-cs
    public class ColorToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return new SolidColorBrush((Color)value);
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value;
        }
    }
    // << radgridview-managing-data-how-to-howto-create-custom-editor-example_3_the_colortobrushconverter_class-cs
}