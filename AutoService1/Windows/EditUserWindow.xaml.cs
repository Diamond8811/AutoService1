using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using System.Windows.Shapes;

namespace AutoService1.Windows
{
    public partial class EditUserWindow : Window, INotifyPropertyChanged
    {
        private Users _user;
        private string _windowTitle;
        private bool _isNewUser;

        public string WindowTitle
        {
            get { return _windowTitle; }
            set
            {
                _windowTitle = value;
                OnPropertyChanged(nameof(WindowTitle));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public EditUserWindow()
        {
            InitializeComponent();
            DataContext = this;
            WindowTitle = "Добавление пользователя";
            _user = new Users
            {
                IsActive = true,
                CreatedDate = DateTime.Today
            };
            _isNewUser = true;
        }

        public EditUserWindow(Users user)
        {
            InitializeComponent();
            DataContext = this;
            WindowTitle = "Редактирование пользователя";
            _user = user;
            _isNewUser = false;
            LoadUserData();
        }

        private void LoadUserData()
        {
            try
            {
                TxtUsername.Text = _user.Username;
                TxtFullName.Text = _user.FullName;
                TxtPhone.Text = _user.Phone ?? "";
                TxtEmail.Text = _user.Email ?? "";
                ChkIsActive.IsChecked = _user.IsActive;

                // Установка роли
                if (!string.IsNullOrEmpty(_user.Role))
                {
                    foreach (ComboBoxItem item in CmbRole.Items)
                    {
                        if (item.Content.ToString() == _user.Role)
                        {
                            CmbRole.SelectedItem = item;
                            break;
                        }
                    }
                }
                else
                {
                    CmbRole.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                using (var context = new AutoServiceManagementEntities())
                {
                    var selectedRole = CmbRole.SelectedItem as ComboBoxItem;
                    if (selectedRole == null)
                    {
                        MessageBox.Show("Выберите роль пользователя", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (_isNewUser)
                    {
                        // Создание нового пользователя
                        var newUser = new Users
                        {
                            Username = TxtUsername.Text.Trim(),
                            Password = TxtPassword.Password, // Пароль в открытом виде - нужно хешировать в реальном приложении
                            FullName = TxtFullName.Text.Trim(),
                            Role = selectedRole.Content.ToString(),
                            Phone = string.IsNullOrWhiteSpace(TxtPhone.Text) ? null : TxtPhone.Text.Trim(),
                            Email = string.IsNullOrWhiteSpace(TxtEmail.Text) ? null : TxtEmail.Text.Trim(),
                            IsActive = ChkIsActive.IsChecked ?? true,
                            CreatedDate = DateTime.Today
                        };
                        context.Users.Add(newUser);
                    }
                    else
                    {
                        // Обновление существующего пользователя
                        var existingUser = context.Users.Find(_user.UserID);
                        if (existingUser != null)
                        {
                            existingUser.Username = TxtUsername.Text.Trim();

                            // Обновляем пароль только если он введен
                            if (!string.IsNullOrWhiteSpace(TxtPassword.Password))
                            {
                                existingUser.Password = TxtPassword.Password;
                            }

                            existingUser.FullName = TxtFullName.Text.Trim();
                            existingUser.Role = selectedRole.Content.ToString();
                            existingUser.Phone = string.IsNullOrWhiteSpace(TxtPhone.Text) ? null : TxtPhone.Text.Trim();
                            existingUser.Email = string.IsNullOrWhiteSpace(TxtEmail.Text) ? null : TxtEmail.Text.Trim();
                            existingUser.IsActive = ChkIsActive.IsChecked ?? true;
                        }
                    }

                    context.SaveChanges();
                    DialogResult = true;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(TxtUsername.Text))
            {
                MessageBox.Show("Введите логин пользователя", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                TxtUsername.Focus();
                return false;
            }

            if (_isNewUser && string.IsNullOrWhiteSpace(TxtPassword.Password))
            {
                MessageBox.Show("Введите пароль для нового пользователя", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                TxtPassword.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(TxtFullName.Text))
            {
                MessageBox.Show("Введите ФИО пользователя", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                TxtFullName.Focus();
                return false;
            }

            if (CmbRole.SelectedItem == null)
            {
                MessageBox.Show("Выберите роль пользователя", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                CmbRole.Focus();
                return false;
            }

            return true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}