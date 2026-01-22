using MaybeNewMethod.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MaybeNewMethod
{
    /// <summary>
    /// Interaction logic for ProductItem.xaml
    /// </summary>
    public partial class ProductItem : UserControl
    {
        private Product CurrentProduct;
        public event Action Editing;

        public ProductItem(Product product)
        {
            InitializeComponent();
            CurrentProduct = product;
            MouseDoubleClick += UserControl_MouseDoubleClick;
            InitProduct();
        }

        private void InitProduct()
        {
            CategoryAndName.Content = $"{CurrentProduct.Category} | {CurrentProduct.ProductName}";
            Description.Content = "Описание товара: " + CurrentProduct.Description;
            Fabric.Content = "Производитель: " + CurrentProduct.Fabric;
            Supplier.Content = "Поставщик: " + CurrentProduct.Supplier;
            if(CurrentProduct.Discount > 15)
            {
                Background = (Brush)Application.Current.Resources["Discount"];
            }
            OldPrice.Text = CurrentProduct.Price.ToString("F2");
            if (CurrentProduct.Discount > 0)
            {
                OldPrice.TextDecorations = TextDecorations.Strikethrough;
                OldPrice.Foreground = Brushes.Red;
                NewPrice.Text = (CurrentProduct.Price - CurrentProduct.Price * 
                    ((double)CurrentProduct.Discount / 100)).ToString("F2");
            }
            else { 
                NewPrice.Visibility = Visibility.Collapsed;
            }
            Unit.Content = "Единица измерения: " + CurrentProduct.Unit;
            Amount.Content = "Количество на складе: " + CurrentProduct.Amount;
            if(CurrentProduct.Amount == 0)
            {
                Background = Brushes.LightBlue;
            }
            Discount.Content = CurrentProduct.Discount.ToString();
        }

        private void UserControl_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            AddEditProductWindow wnd = new AddEditProductWindow(CurrentProduct)
            {
                Owner = Application.Current.MainWindow
            };
            wnd.Closed += (s, args) => Editing?.Invoke();
            wnd.ShowDialog();
        }
    }
}
