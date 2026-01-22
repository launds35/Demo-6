using MaybeNewMethod.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MaybeNewMethod
{
    /// <summary>
    /// Interaction logic for ProductItem.xaml
    /// </summary>
    public partial class ProductItem : UserControl
    {
        private Product CurrentProduct;
        public event Action Editing;

        public ProductItem(Product product, bool isAdmin)
        {
            InitializeComponent();
            CurrentProduct = product;
            if (isAdmin) 
            {
                MouseDoubleClick += UserControl_MouseDoubleClick;
            }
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
            if (CurrentProduct.Photo != null)
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Pictures", CurrentProduct.Photo);
                if (File.Exists(path))
                {
                    var img = new BitmapImage();
                    img.BeginInit();
                    img.UriSource = new Uri(path);
                    img.CacheOption = BitmapCacheOption.OnLoad;
                    img.EndInit();
                    ImageBox.Source = img;
                }
                
            }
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
