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
    /// Логика взаимодействия для EditCarWindow.xaml
    /// </summary>
    public partial class EditCarWindow : Window, INotifyPropertyChanged
    {
        private Cars _car;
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

        public EditCarWindow()
        {
            InitializeComponent();
            DataContext = this;
            WindowTitle = "Добавление автомобиля";
            _car = new Cars();
            LoadClients();
        }

        public EditCarWindow(Cars car)
        {
            InitializeComponent();
            DataContext = this;
            WindowTitle = "Редактирование автомобиля";
            _car = car;
            LoadClients();
            LoadCarData();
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

                    CmbClient.ItemsSource = clients;

                    if (_car.ClientID > 0)
                    {
                        CmbClient.SelectedValue = _car.ClientID;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клиентов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadCarData()
        {
            TxtBrand.Text = _car.Brand;
            TxtModel.Text = _car.Model;
            TxtYear.Text = _car.Year?.ToString() ?? "";
            TxtVIN.Text = _car.VIN ?? "";
            TxtLicensePlate.Text = _car.LicensePlate ?? "";
            TxtColor.Text = _car.Color ?? "";

            if (_car.ClientID > 0)
            {
                CmbClient.SelectedValue = _car.ClientID;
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
                    var selectedClient = CmbClient.SelectedItem as Clients;

                    _car.ClientID = selectedClient.ClientID;
                    _car.Brand = TxtBrand.Text.Trim();
                    _car.Model = TxtModel.Text.Trim();
                    _car.Year = int.TryParse(TxtYear.Text, out int year) ? year : (int?)null;
                    _car.VIN = string.IsNullOrWhiteSpace(TxtVIN.Text) ? null : TxtVIN.Text.Trim();
                    _car.LicensePlate = string.IsNullOrWhiteSpace(TxtLicensePlate.Text) ? null : TxtLicensePlate.Text.Trim();
                    _car.Color = string.IsNullOrWhiteSpace(TxtColor.Text) ? null : TxtColor.Text.Trim();

                    if (_car.CarID == 0) // Новый автомобиль
                    {
                        context.Cars.Add(_car);
                    }
                    else // Редактирование
                    {
                        var existingCar = context.Cars.Find(_car.CarID);
                        if (existingCar != null)
                        {
                            existingCar.ClientID = _car.ClientID;
                            existingCar.Brand = _car.Brand;
                            existingCar.Model = _car.Model;
                            existingCar.Year = _car.Year;
                            existingCar.VIN = _car.VIN;
                            existingCar.LicensePlate = _car.LicensePlate;
                            existingCar.Color = _car.Color;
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
            if (CmbClient.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(TxtBrand.Text))
            {
                MessageBox.Show("Введите марку автомобиля", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(TxtModel.Text))
            {
                MessageBox.Show("Введите модель автомобиля", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(TxtYear.Text) &&
                (!int.TryParse(TxtYear.Text, out int year) || year < 1900 || year > DateTime.Now.Year + 1))
            {
                MessageBox.Show("Введите корректный год выпуска", "Ошибка",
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
