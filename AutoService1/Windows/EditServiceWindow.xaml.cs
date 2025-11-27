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
    /// Логика взаимодействия для EditServiceWindow.xaml
    /// </summary>
    public partial class EditServiceWindow : Window, INotifyPropertyChanged
    {
        private Services _service;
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

        public EditServiceWindow()
        {
            InitializeComponent();
            DataContext = this;
            WindowTitle = "Добавление услуги";
            _service = new Services { IsActive = true };
        }

        public EditServiceWindow(Services service)
        {
            InitializeComponent();
            DataContext = this;
            WindowTitle = "Редактирование услуги";
            _service = service;
            LoadServiceData();
        }

        private void LoadServiceData()
        {
            TxtName.Text = _service.Name;
            TxtDescription.Text = _service.Description ?? "";
            TxtDuration.Text = _service.Duration.ToString();
            TxtPrice.Text = _service.Price.ToString();
            ChkIsActive.IsChecked = _service.IsActive;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                using (var context = new AutoServiceManagementEntities())
                {
                    _service.Name = TxtName.Text.Trim();
                    _service.Description = string.IsNullOrWhiteSpace(TxtDescription.Text) ? null : TxtDescription.Text.Trim();
                    _service.Duration = int.Parse(TxtDuration.Text);
                    _service.Price = decimal.Parse(TxtPrice.Text);
                    _service.IsActive = ChkIsActive.IsChecked ?? true;

                    if (_service.ServiceID == 0) // Новая услуга
                    {
                        context.Services.Add(_service);
                    }
                    else // Редактирование
                    {
                        var existingService = context.Services.Find(_service.ServiceID);
                        if (existingService != null)
                        {
                            existingService.Name = _service.Name;
                            existingService.Description = _service.Description;
                            existingService.Duration = _service.Duration;
                            existingService.Price = _service.Price;
                            existingService.IsActive = _service.IsActive;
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

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("Введите название услуги", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (!int.TryParse(TxtDuration.Text, out int duration) || duration <= 0)
            {
                MessageBox.Show("Введите корректную длительность (положительное число)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (!decimal.TryParse(TxtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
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
