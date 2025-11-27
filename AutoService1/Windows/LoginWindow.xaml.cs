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
using System.Windows.Shapes;

namespace AutoService1.Windows
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public event EventHandler LoginSuccessful;

        public LoginWindow()
        {
            InitializeComponent();
            TxtUsername.Focus();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = TxtUsername.Text.Trim();
            string password = TxtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Введите имя пользователя и пароль");
                return;
            }

            try
            {
                using (var context = new AutoServiceManagementEntities())
                {
                    var user = context.Users
                        .FirstOrDefault(u => u.Username == username &&
                                           u.Password == password &&
                                           u.IsActive);

                    if (user != null)
                    {
                        // Сохраняем информацию о текущем пользователе
                        Application.Current.Properties["CurrentUser"] = user;
                        LoginSuccessful?.Invoke(this, EventArgs.Empty);
                        this.Close();
                    }
                    else
                    {
                        ShowError("Неверное имя пользователя или пароль");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка подключения к базе данных: {ex.Message}");
            }
        }

        private void ShowError(string message)
        {
            TxtError.Text = message;
            TxtError.Visibility = Visibility.Visible;

            // Анимация появления ошибки
            var animation = new System.Windows.Media.Animation.DoubleAnimation(0, 1,
                TimeSpan.FromSeconds(0.3));
            TxtError.BeginAnimation(OpacityProperty, animation);
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }

        private void TxtUsername_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
