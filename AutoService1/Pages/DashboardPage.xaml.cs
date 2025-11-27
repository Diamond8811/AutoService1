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
    /// Логика взаимодействия для DashboardPage.xaml
    /// </summary>
    public partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            InitializeComponent();
            Loaded += DashboardPage_Loaded;
        }

        private void DashboardPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadStatistics();
            LoadRecentOrders();
        }

        private void LoadStatistics()
        {
            try
            {
                using (var context = new AutoServiceManagementEntities())
                {
                    // Клиенты
                    var clientsCount = context.Clients.Count();
                    TxtClientsCount.Text = clientsCount.ToString();

                    // Активные заказы
                    var activeOrders = context.Orders
                        .Count(o => o.Status == "Scheduled" || o.Status == "InProgress");
                    TxtOrdersCount.Text = activeOrders.ToString();

                    // Запчасти
                    var partsCount = context.Parts
                        .Where(p => p.IsActive)
                        .Sum(p => (int?)p.Quantity) ?? 0;
                    TxtPartsCount.Text = partsCount.ToString();

                    // Доход за текущий месяц
                    var currentMonth = DateTime.Now.Month;
                    var currentYear = DateTime.Now.Year;
                    var revenue = context.Payments
                        .Where(p => p.PaymentDate.Month == currentMonth &&
                                   p.PaymentDate.Year == currentYear)
                        .Sum(p => (decimal?)p.Amount) ?? 0;
                    TxtRevenue.Text = $"{revenue:##,##0} ₽";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadRecentOrders()
        {
            try
            {
                using (var context = new AutoServiceManagementEntities())
                {
                    var recentOrders = context.Orders
                        .Include(o => o.Clients)
                        .Include(o => o.Cars)
                        .OrderByDescending(o => o.ScheduledDate)
                        .Take(10)
                        .ToList();

                    RecentOrdersGrid.ItemsSource = recentOrders;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnClients_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                NavigationService?.Navigate(new ClientsPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка перехода: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                NavigationService?.Navigate(new OrdersPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка перехода: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnParts_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                NavigationService?.Navigate(new PartsPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка перехода: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnServices_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                NavigationService?.Navigate(new ServicesPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка перехода: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnUsers_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                NavigationService?.Navigate(new UsersPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка перехода: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCars_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                NavigationService?.Navigate(new CarsPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка перехода: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
