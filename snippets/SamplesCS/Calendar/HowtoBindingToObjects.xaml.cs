using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Calendar
{
    public partial class HowtoBindingToObjects : Window
    {
        public HowtoBindingToObjects()
        {
            this.InitializeComponent();
        }

        // >> radcalendar-howto-binding-to-objects-block_2-cs
        public partial class Default_Cs : UserControl
        {
            OrderInfo myOrderInfo;
            public Default_Cs()
            {
                myOrderInfo = new OrderInfo()
                {
                    ArrivalDate = DateTime.Today.AddDays(3),
                    ProductName = "Good CDs"
                };
                // The object is set as data context of a parent of the controls, this way 
                // it appears both in the TextBlock and the Calendar.
                this.DataContext = myOrderInfo;
            }
            private void Button_Click(object sender, RoutedEventArgs e)
            {
                if (myOrderInfo.ArrivalDate.HasValue)
                {
                    myOrderInfo.ArrivalDate = myOrderInfo.ArrivalDate.Value.AddDays(1);
                }
            }
        }

        /// <summary>
        /// The business object that will be bound to the control.
        /// </summary>
        public class OrderInfo : INotifyPropertyChanged
        {
            private DateTime? arrivalDate;
            /// <summary>
            /// Gets or sets the date on which the delivery is expected to arrive.
            /// </summary>
            public DateTime? ArrivalDate
            {
                get
                {
                    return this.arrivalDate;
                }
                set
                {
                    if (this.arrivalDate != value)
                    {
                        this.arrivalDate = value;
                        OnPropertyChanged("ArrivalDate");
                    }
                }
            }

            private String productName;
            /// <summary>
            /// Gets or sets the name of the product.
            /// </summary>
            public String ProductName
            {
                get
                {
                    return this.productName;
                }
                set
                {
                    if (this.productName != value)
                    {
                        this.productName = value;
                        OnPropertyChanged("ProductName");
                    }
                }
            }
            /// <summary>
            ///     Called when the value of a property changes.
            /// </summary>
            /// <param name="propertyName">The name of the property that has changed.</param>
            protected virtual void OnPropertyChanged(String propertyName)
            {
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
                }
            }
            /// <summary>
            ///     Raised when the value of one of the properties changes.
            /// </summary>
            public event PropertyChangedEventHandler PropertyChanged;
        }
        // << radcalendar-howto-binding-to-objects-block_2-cs
        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}