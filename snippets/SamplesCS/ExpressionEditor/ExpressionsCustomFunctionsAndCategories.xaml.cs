using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.ComponentModel;
using Telerik.Windows.Controls.Expressions;
using Telerik.Expressions;

namespace WpfApplication.SamplesCS.ExpressionEditor
{
    public partial class ExpressionsCustomFunctionsAndCategories : Window
    {
        public ExpressionsCustomFunctionsAndCategories()
        {
            this.InitializeComponent();
        }

        // >> radexpressioneditor-expressions-custom-functions-and-categories-block_1-cs

        public class CustomExpressionEditorViewModel : ExpressionEditorViewModel
        {
            protected override IEnumerable<EditorCategoryModel> GenerateCategories()
            {
                return base.GenerateCategories();
            }

            protected override IEnumerable<EditorModelBase> GetFunctionsItemModels()
            {
                return base.GetFunctionsItemModels();
            }

            protected override IEnumerable<EditorModelBase> GetFieldsItemModels(object currentItem)
            {
                return base.GetFieldsItemModels(currentItem);
            }

            protected override IEnumerable<EditorModelBase> GetOperatorsItemModels()
            {
                return base.GetOperatorsItemModels();
            }

            protected override IEnumerable<EditorModelBase> GetConstantsItemModels()
            {
                return base.GetConstantsItemModels();
            }

            protected override EditorCategoryModel GetFieldsCategory()
            {
                return base.GetFieldsCategory();
            }
        }
        // << radexpressioneditor-expressions-custom-functions-and-categories-block_1-cs

        private void SetViewModel()
        {
            // >> radexpressioneditor-expressions-custom-functions-and-categories-block_2-cs

            this.ExpressionEditor.ViewModel = new CustomExpressionEditorViewModel();
            // << radexpressioneditor-expressions-custom-functions-and-categories-block_2-cs
        }

        public class CustomExpressionEditorViewModelExtended : ExpressionEditorViewModel
        {
            // >> radexpressioneditor-expressions-custom-functions-and-categories-block_3-cs

            protected override IEnumerable<EditorCategoryModel> GenerateCategories()
            {
                List<EditorCategoryModel> list = new List<EditorCategoryModel>(base.GenerateCategories());

                EditorCategoryModel favorites = new EditorCategoryModel("Favorites");
                EditorCategoryModel math = new EditorCategoryModel("Math");
                EditorCategoryModel dateTime = new EditorCategoryModel("DateTime");

                math.Children.Add(new FunctionEditorItemModel(typeof(Math).GetMethod("Abs", BindingFlags.Public | BindingFlags.Static, null, new Type[] { typeof(double) }, null), favorites.Name));
                math.Children.Add(new FunctionEditorItemModel(typeof(Math).GetMethod("Acos", BindingFlags.Public | BindingFlags.Static), favorites.Name));
                math.Children.Add(new FunctionEditorItemModel(typeof(Math).GetMethod("Atan", BindingFlags.Public | BindingFlags.Static), favorites.Name));
                math.Children.Add(new FunctionEditorItemModel(typeof(Math).GetMethod("Sqrt", BindingFlags.Public | BindingFlags.Static), favorites.Name));
                dateTime.Children.Add(new FunctionEditorItemModel(typeof(DateTime).GetMethod("IsLeapYear", BindingFlags.Public | BindingFlags.Static), favorites.Name));

                favorites.Children.Add(math);
                favorites.Children.Add(dateTime);

                list.Add(favorites);

                return list;
            }
            // << radexpressioneditor-expressions-custom-functions-and-categories-block_3-cs

            // >> radexpressioneditor-expressions-custom-functions-and-categories-custom_functions_context_class-cs

            public class CustomExpressionFunctionContext : ExpressionFunctionContext
            {
                public CustomExpressionFunctionContext()
        : base(CreateRegistry())
                {
                }

                private static ExpressionFunctionRegistry CreateRegistry()
                {
                    ExpressionFunctionRegistry registry = ExpressionFunctionRegistry.CreateWithBuiltInFunctions();
                    registry.AddGlobalFunction(
                        typeof(CustomExpressionFunctionContext),
                        nameof(Discount),
                        new[] { typeof(double), typeof(double) });
                    registry.AddGlobalFunction(
                        typeof(CustomExpressionFunctionContext),
                        nameof(Surcharge),
                        new[] { typeof(double), typeof(double) });
                    return registry;
                }

                public double Discount(double price, double rate)
                {
                    return price * (1d - rate);
                }

                public double Surcharge(double price, double rate)
                {
                    return price * (1d + rate);
                }
            }
            // << radexpressioneditor-expressions-custom-functions-and-categories-custom_functions_context_class-cs

            private void SetExpressionFunctionContext()
            {
                // >> radexpressioneditor-expressions-custom-functions-and-categories-custom_functions_set_context-cs
                ExpressionFunctionContext.Context = new CustomExpressionFunctionContext();
                // << radexpressioneditor-expressions-custom-functions-and-categories-custom_functions_set_context-cs
            }

            // >> radexpressioneditor-expressions-custom-functions-and-categories-custom_functions_get_functions_item_models-cs

            protected override IEnumerable<EditorModelBase> GetFunctionsItemModels()
            {
                List<EditorModelBase> list = new List<EditorModelBase>(base.GetFunctionsItemModels());

                var other = list.First(x => x.Name == "Other") as EditorCategoryModel;
                other.Children.Insert(5, new FunctionEditorItemModel(typeof(CustomExpressionFunctionContext).GetMethod("OnePlus", BindingFlags.Public | BindingFlags.Instance), other.Name));
                other.Children.Add(new FunctionEditorItemModel(typeof(CustomExpressionFunctionContext).GetMethod("TwoPlus", BindingFlags.Public | BindingFlags.Instance), other.Name));

                return list;
            }
            // << radexpressioneditor-expressions-custom-functions-and-categories-custom_functions_get_functions_item_models-cs

            // >> radexpressioneditor-expressions-custom-functions-and-categories-custom_functions-cs

            protected override IEnumerable<EditorModelBase> GetOperatorsItemModels()
            {
                List<EditorModelBase> list = new List<EditorModelBase>(base.GetOperatorsItemModels());

                list.RemoveAll(m => m.Name.StartsWith("/", System.StringComparison.CurrentCultureIgnoreCase));
                list.RemoveAll(m => m.Name.StartsWith("Or", System.StringComparison.CurrentCultureIgnoreCase));
                list.RemoveAll(m => m.Name.StartsWith("And", System.StringComparison.CurrentCultureIgnoreCase));
                list.RemoveAll(m => m.Name.StartsWith("Not", System.StringComparison.CurrentCultureIgnoreCase));

                return list;
            }

            protected override IEnumerable<EditorModelBase> GetConstantsItemModels()
            {
                List<EditorModelBase> list = new List<EditorModelBase>(base.GetConstantsItemModels());

                list.RemoveAll(m => m.Name.StartsWith("null", System.StringComparison.CurrentCultureIgnoreCase));

                return list;
            }

            protected override IEnumerable<EditorModelBase> GetFieldsItemModels(object currentItem)
            {
                List<EditorModelBase> list = new List<EditorModelBase>(base.GetFieldsItemModels(currentItem));

                list.RemoveAll(m => m.Name.StartsWith("Discontinued", System.StringComparison.CurrentCultureIgnoreCase));

                return list;
            }

            protected override EditorCategoryModel GetFieldsCategory()
            {
                var fields = base.GetFieldsCategory();
                if (fields.Children.Any())
                {
                    var subcategory = new EditorCategoryModel("Subcategory");
                    subcategory.Children.Add(fields.Children.First(x => x.Name == "Car"));
                    fields.Children.Add(subcategory);
                }

                return fields;
            }
            // << radexpressioneditor-expressions-custom-functions-and-categories-custom_functions-cs
        }
    }
}