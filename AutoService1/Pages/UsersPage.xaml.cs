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
    /// Логика взаимодействия для UsersPage.xaml
    /// </summary>
    public partial class UsersPage : Page
    {
        private bool _isLoaded = false;

        public UsersPage()
        {
            InitializeComponent();
            Loaded += UsersPage_Loaded;
        }

        private void UsersPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (!_isLoaded)
            {
                LoadUsers();
                InitializeFilters();
                _isLoaded = true;
            }
        }

        private void InitializeFilters()
        {
            // Инициализация фильтров после загрузки данных
            if (CmbRoleFilter != null && CmbRoleFilter.Items.Count > 0)
            {
                CmbRoleFilter.SelectedIndex = 0;
            }
        }

        private void LoadUsers()
        {
            try
            {
                // Проверяем инициализацию UsersGrid
                if (UsersGrid == null)
                {
                    // Если UsersGrid еще не инициализирован, откладываем загрузку
                    Dispatcher.BeginInvoke(new Action(LoadUsers), System.Windows.Threading.DispatcherPriority.Background);
                    return;
                }

                using (var context = new AutoServiceManagementEntities())
                {
                    var users = context.Users
                        .OrderBy(u => u.FullName)
                        .ToList();

                    UsersGrid.ItemsSource = users;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new EditUserWindow();
                if (dialog.ShowDialog() == true)
                {
                    LoadUsers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnEditUser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (UsersGrid == null || UsersGrid.SelectedItem == null)
                {
                    MessageBox.Show("Выберите пользователя для редактирования", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var selectedUser = UsersGrid.SelectedItem as Users;
                if (selectedUser == null)
                {
                    MessageBox.Show("Ошибка выбора пользователя", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var dialog = new EditUserWindow(selectedUser);
                if (dialog.ShowDialog() == true)
                {
                    LoadUsers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при редактировании пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (UsersGrid == null || UsersGrid.SelectedItem == null)
                {
                    MessageBox.Show("Выберите пользователя для удаления", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var selectedUser = UsersGrid.SelectedItem as Users;
                if (selectedUser == null) return;

                var result = MessageBox.Show($"Вы уверены, что хотите удалить пользователя {selectedUser.FullName}?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    using (var context = new AutoServiceManagementEntities())
                    {
                        var user = context.Users.Find(selectedUser.UserID);
                        if (user != null)
                        {
                            // Проверяем, используется ли пользователь в заказах
                            var usedInOrders = context.Orders.Any(o => o.MechanicID == user.UserID);
                            var usedInOrderServices = context.OrderServices.Any(os => os.MechanicID == user.UserID);

                            if (usedInOrders || usedInOrderServices)
                            {
                                MessageBox.Show("Невозможно удалить пользователя, который используется в заказах или услугах",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                                return;
                            }

                            context.Users.Remove(user);
                            context.SaveChanges();
                            LoadUsers();

                            MessageBox.Show("Пользователь успешно удален", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CmbRoleFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Добавляем проверку на null и на начальную загрузку
            if (CmbRoleFilter == null || UsersGrid == null || e.AddedItems.Count == 0)
                return;

            FilterUsers();
        }

        private void FilterUsers()
        {
            try
            {
                // Проверяем инициализацию элементов управления
                if (CmbRoleFilter == null || UsersGrid == null)
                {
                    return;
                }

                var selectedItem = CmbRoleFilter.SelectedItem as ComboBoxItem;
                if (selectedItem == null) return;

                var roleFilter = selectedItem.Content.ToString();

                using (var context = new AutoServiceManagementEntities())
                {
                    IQueryable<Users> query = context.Users;

                    if (roleFilter != "Все роли" && !string.IsNullOrEmpty(roleFilter))
                    {
                        query = query.Where(u => u.Role == roleFilter);
                    }

                    var users = query.OrderBy(u => u.FullName).ToList();
                    UsersGrid.ItemsSource = users;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UsersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Дополнительная логика при выборе пользователя
        }
    }
}