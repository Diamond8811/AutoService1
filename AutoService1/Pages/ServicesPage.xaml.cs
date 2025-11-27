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

namespace AutoService1.Pages
{
    /// <summary>
    /// Логика взаимодействия для ServicesPage.xaml
    /// </summary>
    public partial class ServicesPage : Page
    {
        public ServicesPage()
        {
            InitializeComponent();
            Loaded += ServicesPage_Loaded;
        }

        private void ServicesPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadServices();
        }

        private void LoadServices()
        {
            try
            {
                using (var context = new AutoServiceManagementEntities())
                {
                    var services = context.Services
                        .OrderBy(s => s.Name)
                        .ToList();

                    ServicesGrid.ItemsSource = services;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки услуг: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddService_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new EditServiceWindow();
            if (dialog.ShowDialog() == true)
            {
                LoadServices();
            }
        }

        private void BtnEditService_Click(object sender, RoutedEventArgs e)
        {
            var selectedService = ServicesGrid.SelectedItem as Services;
            if (selectedService == null)
            {
                MessageBox.Show("Выберите услугу для редактирования", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new EditServiceWindow(selectedService);
            if (dialog.ShowDialog() == true)
            {
                LoadServices();
            }
        }

        private void BtnDeleteService_Click(object sender, RoutedEventArgs e)
        {
            var selectedService = ServicesGrid.SelectedItem as Services;
            if (selectedService == null)
            {
                MessageBox.Show("Выберите услугу для удаления", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить услугу {selectedService.Name}?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (var context = new AutoServiceManagementEntities())
                    {
                        var service = context.Services.Find(selectedService.ServiceID);
                        if (service != null)
                        {
                            // Проверяем, используется ли услуга в заказах
                            var usedInOrders = context.OrderServices.Any(os => os.ServiceID == service.ServiceID);
                            if (usedInOrders)
                            {
                                MessageBox.Show("Невозможно удалить услугу, которая используется в заказах",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                                return;
                            }

                            context.Services.Remove(service);
                            context.SaveChanges();
                            LoadServices();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления услуги: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ServicesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Дополнительная логика при выборе услуги
        }
    }
}
