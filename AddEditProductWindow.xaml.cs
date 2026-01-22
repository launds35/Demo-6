using MaybeNewMethod.Data;
using MaybeNewMethod.Models;
using System;
using System.Collections.Generic;
using System.IO;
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

namespace MaybeNewMethod
{
    /// <summary>
    /// Interaction logic for AddEditProductWindow.xaml
    /// </summary>
    public partial class AddEditProductWindow : Window
    {
        private Product CurrentProduct = null;
        private int CurrentId;


        public AddEditProductWindow(Product product)
        {
            InitializeComponent();
            if (product == null)
            {
                InitAddWindow();
            }
            else
            {
                CurrentProduct = product;
                InitEditWindow();
            }
            InitImageBox();
            InitComboBoxes();
        }

        private void InitComboBoxes()
        {
            var unit = DbHelper.GetCBItems("Unit");
            var supplier = DbHelper.GetCBItems("Supplier");
            var category = DbHelper.GetCBItems("Category");
            var fabric = DbHelper.GetCBItems("Fabric");

            var item = new ComboBoxItems { Id = 0, Name = "Не выбрано" };
            unit.Insert(0, item);
            supplier.Insert(0, item);
            category.Insert(0, item);
            fabric.Insert(0, item);

            Unit.ItemsSource = unit;
            Supplier.ItemsSource = supplier;
            Category.ItemsSource = category;
            Fabric.ItemsSource = fabric;

            Unit.SelectedValuePath = "Id";
            Unit.DisplayMemberPath = "Name";
            Supplier.SelectedValuePath = "Id";
            Supplier.DisplayMemberPath = "Name";
            Category.SelectedValuePath = "Id";
            Category.DisplayMemberPath = "Name";
            Fabric.SelectedValuePath = "Id";
            Fabric.DisplayMemberPath = "Name";
        }

        private void InitAddWindow()
        {
            CurrentId = DbHelper.GetMaxId() + 1;
            IdLabel.Visibility = Visibility.Collapsed;
            DeleteButton.Visibility = Visibility.Collapsed;
            Title = "Добавление товара";
            Unit.SelectedIndex = 0;
            Category.SelectedIndex = 0;
            Fabric.SelectedIndex = 0;
            Supplier.SelectedIndex = 0;
        }

        private void InitEditWindow() 
        {
            CurrentId = CurrentProduct.Id;
            Title = "Редактирование товара";
            Article.Text = CurrentProduct.Article;
            Description.Text = CurrentProduct.Description;
            ProductName.Text = CurrentProduct.ProductName;
            Price.Text = CurrentProduct.Price.ToString();
            Discount.Text = CurrentProduct.Discount.ToString();
            Amount.Text = CurrentProduct.Amount.ToString();
            Unit.SelectedIndex = CurrentProduct.UnitId;
            Category.SelectedIndex = CurrentProduct.CategoryId;
            Fabric.SelectedIndex = CurrentProduct.FabricId;
            Supplier.SelectedIndex = CurrentProduct.SupplierId;
        }

        private void InitImageBox()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Pictures", $"{CurrentId}.jpg" );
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

        private void ChooseButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void AddEditButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Price_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if(!char.IsDigit(e.Text, 0) && e.Text == ".")
            {
                e.Handled = true;
            }
            TextBox textBox = sender as TextBox;
            if (textBox.Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void Amount_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, 0))
            {
                e.Handled = true;
            }
        }

        private void Article_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if(textBox.Text.Length >= 6)
            {
                e.Handled = true;
            }
        }

        private void Discount_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, 0))
            {
                e.Handled = true;
            }
        }
    }
}
