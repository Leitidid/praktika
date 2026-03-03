using Microsoft.EntityFrameworkCore;
using praktika.Helpers;
using praktika.ModelsDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace praktika.Windows
{
    /// <summary>
    /// Главное окно приложения - каталог товаров
    /// </summary>
    public partial class MainWindow : Window
    {
        // Инициализируем сразу, чтобы не было null
        private List<Product> _allProducts = new List<Product>();
        private Dishes1Context? _context;

        public MainWindow()
        {
            InitializeComponent();
            // Создаём контекст только после инициализации компонентов
            _context = new Dishes1Context();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Отображение ФИО (с защитой от null)
                if (GlobalData.CurrentUser != null && GlobalData.CurrentUser.Id != 0)
                    LblUserFio.Text = GlobalData.CurrentUser.Fio ?? "Гость";
                else
                    LblUserFio.Text = "Гость";

                // Загрузка товаров
                LoadProductsFromDatabase();

                // Заполнение фильтра производителей
                LoadManufacturers();

                // Права доступа (с защитой от null)
                if (GlobalData.CurrentUser?.IdRoleNavigation?.Role1 == "Admin")
                {
                    BtnAdd.Visibility = Visibility.Visible;
                    BtnEdit.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке окна: {ex.Message}\n{ex.InnerException?.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Загрузка товаров из базы данных
        /// </summary>
        private void LoadProductsFromDatabase()
        {
            try
            {
                if (_context == null) return;

                _allProducts = _context.Products
                    .Include(p => p.IdManufacturerNavigation)
                    .Include(p => p.IdNameNavigation)
                    .Include(p => p.IdTypeNavigation)
                    .ToList();

                LoadProducts(_allProducts);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                _allProducts = new List<Product>(); // На всякий случай
            }
        }

        
        private void LoadManufacturers()
        {
            try
            {
                if (_context == null) return;

                var manufacturers = _context.Manufacturers
                    .Select(m => m.Name)
                    .Distinct()
                    .ToList();
                manufacturers.Insert(0, "Все производители");
                CbManufacturer.ItemsSource = manufacturers;
                CbManufacturer.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки производителей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        
        private void LoadProducts(List<Product>? products)
        {
         
            if (products == null)
                products = new List<Product>();

            
            if (DataGridProducts != null)
                DataGridProducts.ItemsSource = products;

            if (LblCount != null)
            {
                int totalCount = _allProducts?.Count ?? 0;
                LblCount.Text = $"{products.Count} из {totalCount}";
            }
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CbManufacturer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

      
        private void ApplyFilters()
        {
          
            if (_allProducts == null) return;

            var query = _allProducts.AsQueryable();

            string search = TbSearch?.Text?.ToLower() ?? "";
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p =>
                    (p.IdNameNavigation != null && p.IdNameNavigation.Name1 != null && p.IdNameNavigation.Name1.ToLower().Contains(search)) ||
                    (p.Description != null && p.Description.ToLower().Contains(search)));
            }

         
            if (CbManufacturer?.SelectedIndex > 0)
            {
                string? selectedManuf = CbManufacturer.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(selectedManuf))
                    query = query.Where(p => p.IdManufacturerNavigation != null && p.IdManufacturerNavigation.Name == selectedManuf);
            }

            // Сортировка по цене
            if (CbSort?.SelectedIndex == 0)
                query = query.OrderBy(p => p.Price);
            else if (CbSort?.SelectedIndex == 1)
                query = query.OrderByDescending(p => p.Price);

            LoadProducts(query.ToList());
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new AuthorizationWindow().Show();
            this.Close();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new ProductEditWindow(null);
            if (editWindow.ShowDialog() == true)
            {
                LoadProductsFromDatabase();
                LoadManufacturers();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DataGridProducts?.SelectedItem is Product selectedProduct)
            {
                var editWindow = new ProductEditWindow(selectedProduct);
                if (editWindow.ShowDialog() == true)
                {
                    LoadProductsFromDatabase();
                    LoadManufacturers();
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}