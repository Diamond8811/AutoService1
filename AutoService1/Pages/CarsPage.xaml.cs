using AutoService1.Windows;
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
using System.Data.Entity;

namespace AutoService1.Pages
{
    /// <summary>
    /// Логика взаимодействия для CarsPage.xaml
    /// </summary>
    public partial class CarsPage : Page
    {
        public CarsPage()
        {
            InitializeComponent();
            Loaded += CarsPage_Loaded;
        }

        private void CarsPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCars();
        }

        private void LoadCars()
        {
            try
            {
                using (var context = new AutoServiceManagementEntities())
                {
                    var cars = context.Cars
                        .Include(c => c.Clients)
                        .OrderBy(c => c.Brand)
                        .ThenBy(c => c.Model)
                        .ToList();

                    CarsGrid.ItemsSource = cars;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки автомобилей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddCar_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new EditCarWindow();
            if (dialog.ShowDialog() == true)
            {
                LoadCars();
            }
        }

        private void BtnEditCar_Click(object sender, RoutedEventArgs e)
        {
            var selectedCar = CarsGrid.SelectedItem as Cars;
            if (selectedCar == null)
            {
                MessageBox.Show("Выберите автомобиль для редактирования", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new EditCarWindow(selectedCar);
            if (dialog.ShowDialog() == true)
            {
                LoadCars();
            }
        }

        private void BtnDeleteCar_Click(object sender, RoutedEventArgs e)
        {
            var selectedCar = CarsGrid.SelectedItem as Cars;
            if (selectedCar == null)
            {
                MessageBox.Show("Выберите автомобиль для удаления", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить автомобиль {selectedCar.Brand} {selectedCar.Model}?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (var context = new AutoServiceManagementEntities())
                    {
                        var car = context.Cars.Find(selectedCar.CarID);
                        if (car != null)
                        {
                            // Проверяем, используется ли автомобиль в заказах
                            var usedInOrders = context.Orders.Any(o => o.CarID == car.CarID);
                            if (usedInOrders)
                            {
                                MessageBox.Show("Невозможно удалить автомобиль, который используется в заказах",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                                return;
                            }

                            context.Cars.Remove(car);
                            context.SaveChanges();
                            LoadCars();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления автомобиля: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void CmbClientFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterCars();
        }

        private void FilterCars()
        {
            var selectedClient = CmbClientFilter.SelectedItem as Clients;
            if (selectedClient == null) return;

            try
            {
                using (var context = new AutoServiceManagementEntities())
                {
                    IQueryable<Cars> query = context.Cars.Include(c => c.Clients);

                    if (selectedClient.ClientID > 0)
                    {
                        query = query.Where(c => c.ClientID == selectedClient.ClientID);
                    }

                    var cars = query
                        .OrderBy(c => c.Brand)
                        .ThenBy(c => c.Model)
                        .ToList();

                    CarsGrid.ItemsSource = cars;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CarsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Дополнительная логика при выборе автомобиля
        }
    }
}
