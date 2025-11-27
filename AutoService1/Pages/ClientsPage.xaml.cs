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
    /// Логика взаимодействия для ClientsPage.xaml
    /// </summary>
    public partial class ClientsPage : Page
    {
        public ClientsPage()
        {
            InitializeComponent();
            Loaded += ClientsPage_Loaded;
        }

        private void ClientsPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadClients();
        }

        private void LoadClients()
        {
            try
            {
                using (var context = new AutoServiceManagementEntities())
                {
                    var clients = context.Clients
                        .OrderBy(c => c.FullName)
                        .ToList();

                    ClientsGrid.ItemsSource = clients;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клиентов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddClient_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new EditClientWindow();
            if (dialog.ShowDialog() == true)
            {
                LoadClients(); // Обновляем список
            }
        }

        private void BtnEditClient_Click(object sender, RoutedEventArgs e)
        {
            var selectedClient = ClientsGrid.SelectedItem as Clients;
            if (selectedClient == null)
            {
                MessageBox.Show("Выберите клиента для редактирования", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new EditClientWindow(selectedClient);
            if (dialog.ShowDialog() == true)
            {
                LoadClients(); // Обновляем список
            }
        }

        private void BtnDeleteClient_Click(object sender, RoutedEventArgs e)
        {
            var selectedClient = ClientsGrid.SelectedItem as Clients;
            if (selectedClient == null)
            {
                MessageBox.Show("Выберите клиента для удаления", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить клиента {selectedClient.FullName}?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (var context = new AutoServiceManagementEntities())
                    {
                        var client = context.Clients.Find(selectedClient.ClientID);
                        if (client != null)
                        {
                            // Проверяем, есть ли связанные автомобили
                            var hasCars = context.Cars.Any(c => c.ClientID == client.ClientID);
                            if (hasCars)
                            {
                                MessageBox.Show("Невозможно удалить клиента, у которого есть автомобили",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                                return;
                            }

                            context.Clients.Remove(client);
                            context.SaveChanges();
                            LoadClients(); // Обновляем список
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления клиента: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            SearchClients();
        }

        private void SearchClients()
        {
            var searchText = TxtSearch.Text.Trim().ToLower();

            try
            {
                using (var context = new AutoServiceManagementEntities())
                {
                    var clients = context.Clients
                        .Where(c => c.FullName.ToLower().Contains(searchText) ||
                                   c.Phone.Contains(searchText) ||
                                   c.Email.ToLower().Contains(searchText))
                        .OrderBy(c => c.FullName)
                        .ToList();

                    ClientsGrid.ItemsSource = clients;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClientsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Можно добавить дополнительную логику при выборе клиента
        }
    }
}
