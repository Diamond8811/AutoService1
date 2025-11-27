using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для EditOrderWindow.xaml
    /// </summary>
    public partial class EditOrderWindow : Window, INotifyPropertyChanged
    {
        private Orders _order;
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

        public EditOrderWindow()
        {
            InitializeComponent();
            DataContext = this;
            WindowTitle = "Новый заказ";
            InitializeNewOrder();
            LoadData();
        }

        public EditOrderWindow(Orders order)
        {
            InitializeComponent();
            DataContext = this;
            WindowTitle = "Редактирование заказа";
            _order = order;
            LoadData();
            LoadOrderData();
        }

        private void InitializeNewOrder()
        {
            _order = new Orders
            {
                CreatedDate = DateTime.Today,
                ScheduledDate = DateTime.Today.AddDays(1),
                ScheduledTime = new TimeSpan(9, 0, 0),
                Status = "Scheduled",
                TotalAmount = 0
            };
        }

        private void LoadData()
        {
            try
            {
                using (var context = new AutoServiceManagementEntities())
                {
                    // Загрузка клиентов
                    var clients = context.Clients.OrderBy(c => c.FullName).ToList();
                    CmbClient.ItemsSource = clients;

                    // Загрузка механиков
                    var mechanics = context.Users
                        .Where(u => u.Role == "Mechanic" && u.IsActive)
                        .OrderBy(u => u.FullName)
                        .ToList();
                    CmbMechanic.ItemsSource = mechanics;

                    // Установка значений по умолчанию
                    if (_order.OrderID == 0)
                    {
                        CmbStatus.SelectedIndex = 0;
                        CmbTime.SelectedIndex = 0;
                        DateScheduled.SelectedDate = DateTime.Today.AddDays(1);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void LoadOrderData()
        {
            try
            {
                DateScheduled.SelectedDate = _order.ScheduledDate;

                // Установка времени
                var timeString = _order.ScheduledTime.ToString(@"hh\:mm");
                foreach (ComboBoxItem item in CmbTime.Items)
                {
                    if (item.Content.ToString() == timeString)
                    {
                        CmbTime.SelectedItem = item;
                        break;
                    }
                }

                // Установка статуса
                if (!string.IsNullOrEmpty(_order.Status))
                {
                    foreach (ComboBoxItem item in CmbStatus.Items)
                    {
                        if (item.Content.ToString() == _order.Status)
                        {
                            CmbStatus.SelectedItem = item;
                            break;
                        }
                    }
                }

                // Установка суммы
                TxtTotalAmount.Text = _order.TotalAmount?.ToString("0.00") ?? "0";

                TxtNotes.Text = _order.Notes ?? "";

                if (_order.ClientID > 0)
                {
                    CmbClient.SelectedValue = _order.ClientID;
                    LoadClientCars(_order.ClientID);
                }
                if (_order.MechanicID > 0)
                {
                    CmbMechanic.SelectedValue = _order.MechanicID;
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка загрузки данных заказа: {ex.Message}");
            }
        }

        private void CmbClient_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedClient = CmbClient.SelectedItem as Clients;
            if (selectedClient != null)
            {
                LoadClientCars(selectedClient.ClientID);
            }
        }

        private void LoadClientCars(int clientId)
        {
            try
            {
                using (var context = new AutoServiceManagementEntities())
                {
                    var cars = context.Cars
                        .Where(c => c.ClientID == clientId)
                        .OrderBy(c => c.Brand)
                        .ThenBy(c => c.Model)
                        .ToList();

                    // Создаем список для отображения с понятным именем
                    var carList = cars.Select(car => new
                    {
                        CarID = car.CarID,
                        DisplayName = $"{car.Brand} {car.Model} {car.Year} {car.LicensePlate}"
                    }).ToList();

                    CmbCar.ItemsSource = carList;

                    if (_order.CarID > 0)
                    {
                        CmbCar.SelectedValue = _order.CarID;
                    }
                    else if (carList.Count > 0)
                    {
                        CmbCar.SelectedIndex = 0;
                    }
                    else
                    {
                        CmbCar.ItemsSource = null;
                        CmbCar.Text = "Нет автомобилей";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка загрузки автомобилей: {ex.Message}");
            }
        }

        // Обработчик для проверки ввода только чисел в поле суммы
        private void TxtTotalAmount_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Разрешаем только цифры и точку/запятую для десятичных чисел
            Regex regex = new Regex(@"^[0-9]*(?:[.,][0-9]*)?$");
            string newText = TxtTotalAmount.Text + e.Text;

            if (!regex.IsMatch(newText))
            {
                e.Handled = true;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                SaveOrder();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void SaveOrder()
        {
            using (var context = new AutoServiceManagementEntities())
            {
                var selectedClient = CmbClient.SelectedItem as Clients;
                var selectedCarItem = CmbCar.SelectedItem;
                var selectedMechanic = CmbMechanic.SelectedItem as Users;
                var selectedStatus = (CmbStatus.SelectedItem as ComboBoxItem)?.Content.ToString();
                var selectedTime = (CmbTime.SelectedItem as ComboBoxItem)?.Content.ToString();

                // Получаем CarID из выбранного элемента
                int carId = 0;
                if (selectedCarItem != null)
                {
                    var carIdProperty = selectedCarItem.GetType().GetProperty("CarID");
                    if (carIdProperty != null)
                    {
                        carId = (int)carIdProperty.GetValue(selectedCarItem);
                    }
                }

                // Парсим время
                if (!TimeSpan.TryParse(selectedTime, out TimeSpan scheduledTime))
                {
                    scheduledTime = new TimeSpan(9, 0, 0);
                }

                // Парсим сумму
                decimal totalAmount = 0;
                if (decimal.TryParse(TxtTotalAmount.Text.Replace(",", "."), out totalAmount))
                {
                    // Округляем до 2 знаков после запятой
                    totalAmount = Math.Round(totalAmount, 2);
                }

                if (_order.OrderID == 0) // Новый заказ
                {
                    var newOrder = new Orders
                    {
                        ClientID = selectedClient.ClientID,
                        CarID = carId,
                        MechanicID = selectedMechanic.UserID,
                        CreatedDate = DateTime.Today,
                        ScheduledDate = DateScheduled.SelectedDate.Value,
                        ScheduledTime = scheduledTime,
                        Status = selectedStatus,
                        TotalAmount = totalAmount,
                        Notes = TxtNotes.Text?.Trim()
                    };

                    context.Orders.Add(newOrder);
                }
                else // Редактирование
                {
                    var existingOrder = context.Orders.Find(_order.OrderID);
                    if (existingOrder != null)
                    {
                        existingOrder.ClientID = selectedClient.ClientID;
                        existingOrder.CarID = carId;
                        existingOrder.MechanicID = selectedMechanic.UserID;
                        existingOrder.ScheduledDate = DateScheduled.SelectedDate.Value;
                        existingOrder.ScheduledTime = scheduledTime;
                        existingOrder.Status = selectedStatus;
                        existingOrder.TotalAmount = totalAmount;
                        existingOrder.Notes = TxtNotes.Text?.Trim();
                    }
                }

                context.SaveChanges();
            }
        }

        private bool ValidateInput()
        {
            if (CmbClient.SelectedItem == null)
            {
                ShowError("Выберите клиента");
                CmbClient.Focus();
                return false;
            }

            if (CmbCar.SelectedItem == null)
            {
                ShowError("Выберите автомобиль");
                CmbCar.Focus();
                return false;
            }

            if (CmbMechanic.SelectedItem == null)
            {
                ShowError("Выберите механика");
                CmbMechanic.Focus();
                return false;
            }

            if (!DateScheduled.SelectedDate.HasValue)
            {
                ShowError("Выберите дату записи");
                DateScheduled.Focus();
                return false;
            }

            if (DateScheduled.SelectedDate.Value < DateTime.Today)
            {
                ShowError("Дата записи не может быть в прошлом");
                DateScheduled.Focus();
                return false;
            }

            if (CmbStatus.SelectedItem == null)
            {
                ShowError("Выберите статус");
                CmbStatus.Focus();
                return false;
            }

            if (CmbTime.SelectedItem == null)
            {
                ShowError("Выберите время");
                CmbTime.Focus();
                return false;
            }

            // Проверка суммы (необязательное поле, но если заполнено - должно быть числом)
            if (!string.IsNullOrWhiteSpace(TxtTotalAmount.Text))
            {
                if (!decimal.TryParse(TxtTotalAmount.Text.Replace(",", "."), out _))
                {
                    ShowError("Сумма должна быть числом");
                    TxtTotalAmount.Focus();
                    return false;
                }
            }

            return true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
