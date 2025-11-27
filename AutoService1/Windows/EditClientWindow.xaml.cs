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
    /// <summary>
    /// Логика взаимодействия для EditClientWindow.xaml
    /// </summary>
    public partial class EditClientWindow : Window, INotifyPropertyChanged
    {
        private Clients _client;
        private string _windowTitle;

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

        public EditClientWindow()
        {
            InitializeComponent();
            DataContext = this;
            WindowTitle = "Добавление клиента";
            _client = new Clients();
        }

        public EditClientWindow(Clients client)
        {
            InitializeComponent();
            DataContext = this;
            WindowTitle = "Редактирование клиента";
            _client = client;
            LoadClientData();
        }

        private void LoadClientData()
        {
            TxtFullName.Text = _client.FullName;
            TxtPhone.Text = _client.Phone;
            TxtEmail.Text = _client.Email ?? "";
            TxtAddress.Text = _client.Address ?? "";
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFullName.Text) ||
                string.IsNullOrWhiteSpace(TxtPhone.Text))
            {
                MessageBox.Show("Заполните обязательные поля (ФИО и Телефон)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                using (var context = new AutoServiceManagementEntities())
                {
                    _client.FullName = TxtFullName.Text.Trim();
                    _client.Phone = TxtPhone.Text.Trim();
                    _client.Email = string.IsNullOrWhiteSpace(TxtEmail.Text) ? null : TxtEmail.Text.Trim();
                    _client.Address = string.IsNullOrWhiteSpace(TxtAddress.Text) ? null : TxtAddress.Text.Trim();

                    if (_client.ClientID == 0) // Новый клиент
                    {
                        context.Clients.Add(_client);
                    }
                    else // Редактирование
                    {
                        var existingClient = context.Clients.Find(_client.ClientID);
                        if (existingClient != null)
                        {
                            existingClient.FullName = _client.FullName;
                            existingClient.Phone = _client.Phone;
                            existingClient.Email = _client.Email;
                            existingClient.Address = _client.Address;
                        }
                    }

                    context.SaveChanges();
                    DialogResult = true;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            this.Close();
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
