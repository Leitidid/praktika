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
        private List<Product> _allProducts = new List<Product>();
        private Dishes1Context _context = new Dishes1Context();

        public MainWindow()
        {
            InitializeComponent();
        }


        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Отображение ФИО
            if (GlobalData.CurrentUser != null && GlobalData.CurrentUser.Id != 0)
                LblUserFio.Text = GlobalData.CurrentUser.Fio ?? "Гость";
            else
                LblUserFio.Text = "Гость";

            // Загрузка товаров
            LoadProductsFromDatabase();

            // Заполнение фильтра производителей
            LoadManufacturers();

            // Права доступа
            if (GlobalData.CurrentUser?.IdRoleNavigation?.Role1 == "Admin")
                BtnAddProduct.Visibility = Visibility.Visible;
        }

        //private void LoadProducts(List<Product> products)
        //{
        //    DataGridProducts.ItemsSource = products;
        //    LblCount.Text = $"{products.Count} из {_allProducts.Count}";
        //}



        private void LoadProductsFromDatabase()
        {
            _allProducts = _context.Products
                .Include(p => p.IdManufacturerNavigation)
                .Include(p => p.IdNameNavigation)
                .Include(p => p.IdTypeNavigation)
                .ToList();

            LoadProducts(_allProducts);
        }

 
        private void LoadManufacturers()
        {
            var manufacturers = _context.Manufacturers
                .Select(m => m.Name)
                .Distinct()
                .ToList();
            manufacturers.Insert(0, "Все производители");
            CbManufacturer.ItemsSource = manufacturers;
            CbManufacturer.SelectedIndex = 0;
        }



        private void LoadProducts(List<Product> products)
        {
            if (products == null)
                products = new List<Product>();

            if (DataGridProducts != null)  // Было LvProducts
                DataGridProducts.ItemsSource = products;  // Было LvProducts

            if (LblCount != null && _allProducts != null)
                LblCount.Text = $"{products.Count} из {_allProducts.Count}";
            else if (LblCount != null)
                LblCount.Text = $"{products.Count} из 0";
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

        /// <summary>
        /// Применение фильтров и сортировки (Real-time)
        /// </summary>
        private void ApplyFilters()
        {
            if (_allProducts == null) return;

            var query = _allProducts.AsQueryable();

            // Поиск по названию и описанию
            string search = TbSearch.Text.ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p =>
                    (p.IdNameNavigation != null && p.IdNameNavigation.Name1 != null && p.IdNameNavigation.Name1.ToLower().Contains(search)) ||
                    (p.Description != null && p.Description.ToLower().Contains(search)));
            }

            // Фильтр по производителю
            if (CbManufacturer.SelectedIndex > 0)
            {
                string selectedManuf = CbManufacturer.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(selectedManuf))
                    query = query.Where(p => p.IdManufacturerNavigation != null && p.IdManufacturerNavigation.Name == selectedManuf);
            }

            // Сортировка по цене
            if (CbSort.SelectedIndex == 0)
                query = query.OrderBy(p => p.Price);
            else if (CbSort.SelectedIndex == 1)
                query = query.OrderByDescending(p => p.Price);

            LoadProducts(query.ToList());
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new AuthorizationWindow().Show();
            this.Close();
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Окно добавления товара будет реализовано на следующем этапе.");
        }
    }
}