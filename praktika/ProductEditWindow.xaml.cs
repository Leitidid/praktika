using Microsoft.Win32;
using praktika.ModelsDB;
using System;
using System.IO;
using System.Linq;
using System.Windows;

namespace praktika
{

    public partial class ProductEditWindow : Window
    {
        private Dishes1Context _context = new Dishes1Context();
        private Product _editingProduct;
        private string _imagePath = "";

        public ProductEditWindow(Product product)
        {
            InitializeComponent();
            _editingProduct = product;
            LoadComboBoxes();

            if (_editingProduct != null)
            {
                Title = "Редактирование товара";
                LoadProductData();
            }
            else
            {
                Title = "Добавление товара";
            }
        }

        private void LoadComboBoxes()
        {
            var categories = _context.Names.Select(n => n.Name1).ToList();
            CbCategory.ItemsSource = categories;

            
            var manufacturers = _context.Manufacturers.Select(m => m.Name).ToList();
            CbManufacturer.ItemsSource = manufacturers;
        }

        private void LoadProductData()
        {
            if (_editingProduct == null) return;

            TbName.Text = _editingProduct.IdNameNavigation?.Name1 ?? "";

          
            TbCount.Text = _editingProduct.Count?.ToString() ?? "0";
            TbPrice.Text = _editingProduct.Price?.ToString() ?? "0";  

            TbDescription.Text = _editingProduct.Description ?? "";
            TbImagePath.Text = _editingProduct.Image ?? "";

            if (_editingProduct.IdNameNavigation != null)
                CbCategory.SelectedItem = _editingProduct.IdNameNavigation.Name1;

            if (_editingProduct.IdManufacturerNavigation != null)
                CbManufacturer.SelectedItem = _editingProduct.IdManufacturerNavigation.Name;
        }

        private void BtnChooseImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (dlg.ShowDialog() == true)
            {
                string appPath = AppDomain.CurrentDomain.BaseDirectory;
                string imagesFolder = Path.Combine(appPath, "Images");

                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);

                string fileName = Path.GetFileName(dlg.FileName);
                string destPath = Path.Combine(imagesFolder, fileName);

             
                ResizeImage(dlg.FileName, destPath, 300, 200);

                _imagePath = Path.Combine("Images", fileName);
                TbImagePath.Text = _imagePath;
            }
        }

        private void ResizeImage(string sourcePath, string destPath, int maxWidth, int maxHeight)
        {
            using (var image = System.Drawing.Image.FromFile(sourcePath))
            {
                var thumbnail = image.GetThumbnailImage(maxWidth, maxHeight, () => false, IntPtr.Zero);
                thumbnail.Save(destPath);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
     
            if (string.IsNullOrWhiteSpace(TbName.Text))
            {
                MessageBox.Show("Введите наименование товара", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

          
            if (!int.TryParse(TbPrice.Text, out int price) || price < 0)
            {
                MessageBox.Show("Некорректная цена", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(TbCount.Text, out int count) || count < 0)
            {
                MessageBox.Show("Некорректное количество", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                using (var context = new Dishes1Context())
                {
                    if (_editingProduct == null)
                    {
                       
                        var newProduct = new Product
                        {
                            IdName = GetCategoryId(CbCategory.SelectedItem?.ToString()),
                            IdManufacturer = GetManufacturerId(CbManufacturer.SelectedItem?.ToString()),

                     
                            Count = count,     
                            Price = price,     

                            Description = TbDescription.Text,
                            Image = _imagePath,
                            Discount = 0,
                            MaxDiscount = 0
                        };
                        context.Products.Add(newProduct);
                    }
                    else
                    {
                       
                        _editingProduct.IdName = GetCategoryId(CbCategory.SelectedItem?.ToString());
                        _editingProduct.IdManufacturer = GetManufacturerId(CbManufacturer.SelectedItem?.ToString());

                        _editingProduct.Count = count;   
                        _editingProduct.Price = price;   
                        _editingProduct.Description = TbDescription.Text;

                        if (!string.IsNullOrEmpty(_imagePath))
                        {
                            if (!string.IsNullOrEmpty(_editingProduct.Image))
                            {
                                string oldPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _editingProduct.Image);
                                if (File.Exists(oldPath))
                                    File.Delete(oldPath);
                            }
                            _editingProduct.Image = _imagePath;
                        }
                    }
                    context.SaveChanges();
                }
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private int? GetCategoryId(string categoryName)
        {
            if (string.IsNullOrEmpty(categoryName)) return null;
            var category = _context.Names.FirstOrDefault(n => n.Name1 == categoryName);
            return category?.Id;
        }

        private int? GetManufacturerId(string manufacturerName)
        {
            if (string.IsNullOrEmpty(manufacturerName)) return null;
            var manufacturer = _context.Manufacturers.FirstOrDefault(m => m.Name == manufacturerName);
            return manufacturer?.Id;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}