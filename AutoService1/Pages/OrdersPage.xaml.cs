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
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        private bool _isLoaded = false;

        public OrdersPage()
        {
            InitializeComponent();
            Loaded += OrdersPage_Loaded;
        }

        private void OrdersPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (!_isLoaded)
            {
                LoadOrders();
                InitializeFilters();
                _isLoaded = true;
            }
        }

        private void InitializeFilters()
        {
            // Инициализация фильтров после загрузки данных
            if (CmbStatusFilter != null && CmbStatusFilter.Items.Count > 0)
            {
                CmbStatusFilter.SelectedIndex = 0;
            }

            if (DateFilter != null)
            {
                DateFilter.SelectedDate = null; // Сбрасываем фильтр по дате
            }
        }

        private void LoadOrders()
        {
            try
            {
                // Проверяем инициализацию OrdersGrid
                if (OrdersGrid == null)
                {
                    // Если OrdersGrid еще не инициализирован, откладываем загрузку
                    Dispatcher.BeginInvoke(new Action(LoadOrders), System.Windows.Threading.DispatcherPriority.Background);
                    return;
                }

                using (var context = new AutoServiceManagementEntities())
                {
                    var orders = context.Orders
                        .Include(o => o.Clients)
                        .Include(o => o.Cars)
                        .Include(o => o.Users)
                        .OrderByDescending(o => o.ScheduledDate)
                        .ThenByDescending(o => o.ScheduledTime)
                        .ToList();

                    OrdersGrid.ItemsSource = orders;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new EditOrderWindow();
                if (dialog.ShowDialog() == true)
                {
                    LoadOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании заказа: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnEditOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (OrdersGrid == null || OrdersGrid.SelectedItem == null)
                {
                    MessageBox.Show("Выберите заказ для редактирования", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var selectedOrder = OrdersGrid.SelectedItem as Orders;
                if (selectedOrder == null)
                {
                    MessageBox.Show("Ошибка выбора заказа", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var dialog = new EditOrderWindow(selectedOrder);
                if (dialog.ShowDialog() == true)
                {
                    LoadOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при редактировании заказа: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (OrdersGrid == null || OrdersGrid.SelectedItem == null)
                {
                    MessageBox.Show("Выберите заказ для удаления", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var selectedOrder = OrdersGrid.SelectedItem as Orders;
                if (selectedOrder == null) return;

                var result = MessageBox.Show($"Вы уверены, что хотите удалить заказ #{selectedOrder.OrderID}?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    using (var context = new AutoServiceManagementEntities())
                    {
                        var order = context.Orders.Find(selectedOrder.OrderID);
                        if (order != null)
                        {
                            // Проверяем связанные данные
                            var hasServices = context.OrderServices.Any(os => os.OrderID == order.OrderID);
                            var hasParts = context.OrderParts.Any(op => op.OrderID == order.OrderID);
                            var hasPayments = context.Payments.Any(p => p.OrderID == order.OrderID);

                            if (hasServices || hasParts || hasPayments)
                            {
                                MessageBox.Show("Невозможно удалить заказ, у которого есть связанные услуги, запчасти или платежи",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                                return;
                            }

                            context.Orders.Remove(order);
                            context.SaveChanges();
                            LoadOrders();

                            MessageBox.Show("Заказ успешно удален", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления заказа: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CmbStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Добавляем проверку на null и на начальную загрузку
            if (CmbStatusFilter == null || OrdersGrid == null || e.AddedItems.Count == 0 || !_isLoaded)
                return;

            FilterOrders();
        }

        private void DateFilter_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            // Добавляем проверку на null и на начальную загрузку
            if (DateFilter == null || OrdersGrid == null || !_isLoaded)
                return;

            FilterOrders();
        }

        private void FilterOrders()
        {
            try
            {
                // Проверяем инициализацию элементов управления
                if (CmbStatusFilter == null || DateFilter == null || OrdersGrid == null)
                {
                    return;
                }

                var selectedStatusItem = CmbStatusFilter.SelectedItem as ComboBoxItem;
                if (selectedStatusItem == null) return;

                var statusFilter = selectedStatusItem.Content.ToString();
                var dateFilter = DateFilter.SelectedDate;

                using (var context = new AutoServiceManagementEntities())
                {
                    IQueryable<Orders> query = context.Orders
                        .Include(o => o.Clients)
                        .Include(o => o.Cars)
                        .Include(o => o.Users);

                    if (statusFilter != "Все статусы" && !string.IsNullOrEmpty(statusFilter))
                    {
                        query = query.Where(o => o.Status == statusFilter);
                    }

                    if (dateFilter.HasValue)
                    {
                        query = query.Where(o => o.ScheduledDate == dateFilter.Value);
                    }

                    var orders = query
                        .OrderByDescending(o => o.ScheduledDate)
                        .ThenByDescending(o => o.ScheduledTime)
                        .ToList();

                    OrdersGrid.ItemsSource = orders;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OrdersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Дополнительная логика при выборе заказа
        }
    }
}