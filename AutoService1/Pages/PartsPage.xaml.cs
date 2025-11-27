using AutoService1.Windows;
using System;
using System.Collections.Generic;
using System.Data.Entity;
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

namespace AutoService1.Pages
{
    /// <summary>
    /// Логика взаимодействия для PartsPage.xaml
    /// </summary>
    public partial class PartsPage : Page
    {
        public PartsPage()
        {
            InitializeComponent();
            Loaded += PartsPage_Loaded;
        }

        private void PartsPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadParts();
            LoadSuppliers();
        }

        private void LoadParts()
        {
            try
            {
                using (var context = new AutoServiceManagementEntities())
                {
                    var parts = context.Parts
                        .Include(p => p.Suppliers)
                        .OrderBy(p => p.Name)
                        .ToList();

                    PartsGrid.ItemsSource = parts;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки запчастей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                using (var context = new AutoServiceManagementEntities())
                {
                    var suppliers = context.Suppliers
                        .OrderBy(s => s.Name)
                        .ToList();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddPart_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new EditPartWindow();
            if (dialog.ShowDialog() == true)
            {
                LoadParts();
            }
        }

        private void BtnEditPart_Click(object sender, RoutedEventArgs e)
        {
            var selectedPart = PartsGrid.SelectedItem as Parts;
            if (selectedPart == null)
            {
                MessageBox.Show("Выберите запчасть для редактирования", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new EditPartWindow(selectedPart);
            if (dialog.ShowDialog() == true)
            {
                LoadParts();
            }
        }

        private void BtnDeletePart_Click(object sender, RoutedEventArgs e)
        {
            var selectedPart = PartsGrid.SelectedItem as Parts;
            if (selectedPart == null)
            {
                MessageBox.Show("Выберите запчасть для удаления", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить запчасть {selectedPart.Name}?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (var context = new AutoServiceManagementEntities())
                    {
                        var part = context.Parts.Find(selectedPart.PartID);
                        if (part != null)
                        {
                            // Проверяем, используется ли запчасть в заказах
                            var usedInOrders = context.OrderParts.Any(op => op.PartID == part.PartID);
                            if (usedInOrders)
                            {
                                MessageBox.Show("Невозможно удалить запчасть, которая используется в заказах",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                                return;
                            }

                            context.Parts.Remove(part);
                            context.SaveChanges();
                            LoadParts();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления запчасти: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void CmbSupplierFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterParts();
        }

        private void FilterParts()
        {
            var selectedSupplier = CmbSupplierFilter.SelectedItem as Suppliers;
            if (selectedSupplier == null) return;

            try
            {
                using (var context = new AutoServiceManagementEntities())
                {
                    IQueryable<Parts> query = context.Parts.Include(p => p.Suppliers);

                    if (selectedSupplier.SupplierID > 0)
                    {
                        query = query.Where(p => p.SupplierID == selectedSupplier.SupplierID);
                    }

                    var parts = query.OrderBy(p => p.Name).ToList();
                    PartsGrid.ItemsSource = parts;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PartsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Дополнительная логика при выборе запчасти
        }
    }
}
