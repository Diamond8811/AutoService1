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
    /// Логика взаимодействия для EditPartWindow.xaml
    /// </summary>
    public partial class EditPartWindow : Window, INotifyPropertyChanged
    {
        private Parts _part;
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

        public EditPartWindow()
        {
            InitializeComponent();
            DataContext = this;
            WindowTitle = "Добавление запчасти";
            _part = new Parts { IsActive = true };
            LoadSuppliers();
        }

        public EditPartWindow(Parts part)
        {
            InitializeComponent();
            DataContext = this;
            WindowTitle = "Редактирование запчасти";
            _part = part;
            LoadSuppliers();
            LoadPartData();
        }

        private void LoadSuppliers()
        {
            try
            {
                using (var context = new AutoServiceManagementEntities())
                {
                    var suppliers = context.Suppliers
                        .OrderBy(s => s.Name)
                        .ToList();

                    CmbSupplier.ItemsSource = suppliers;

                    if (_part.SupplierID.HasValue)
                    {
                        CmbSupplier.SelectedValue = _part.SupplierID.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadPartData()
        {
            TxtName.Text = _part.Name;
            TxtPartNumber.Text = _part.PartNumber;
            TxtCost.Text = _part.Cost.ToString();
            TxtPrice.Text = _part.Price.ToString();
            TxtQuantity.Text = _part.Quantity.ToString();
            TxtMinQuantity.Text = _part.MinQuantity.ToString();
            ChkIsActive.IsChecked = _part.IsActive;

            if (_part.SupplierID.HasValue)
            {
                CmbSupplier.SelectedValue = _part.SupplierID.Value;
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
                    _part.Name = TxtName.Text.Trim();
                    _part.PartNumber = TxtPartNumber.Text.Trim();
                    _part.Cost = decimal.Parse(TxtCost.Text);
                    _part.Price = decimal.Parse(TxtPrice.Text);
                    _part.Quantity = int.Parse(TxtQuantity.Text);
                    _part.MinQuantity = int.Parse(TxtMinQuantity.Text);
                    _part.IsActive = ChkIsActive.IsChecked ?? true;

                    var selectedSupplier = CmbSupplier.SelectedItem as Suppliers;
                    _part.SupplierID = selectedSupplier?.SupplierID;

                    if (_part.PartID == 0) // Новая запчасть
                    {
                        context.Parts.Add(_part);
                    }
                    else // Редактирование
                    {
                        var existingPart = context.Parts.Find(_part.PartID);
                        if (existingPart != null)
                        {
                            existingPart.Name = _part.Name;
                            existingPart.PartNumber = _part.PartNumber;
                            existingPart.SupplierID = _part.SupplierID;
                            existingPart.Cost = _part.Cost;
                            existingPart.Price = _part.Price;
                            existingPart.Quantity = _part.Quantity;
                            existingPart.MinQuantity = _part.MinQuantity;
                            existingPart.IsActive = _part.IsActive;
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
                MessageBox.Show("Введите название запчасти", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(TxtPartNumber.Text))
            {
                MessageBox.Show("Введите артикул", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (!decimal.TryParse(TxtCost.Text, out decimal cost) || cost < 0)
            {
                MessageBox.Show("Введите корректную себестоимость", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (!decimal.TryParse(TxtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (!int.TryParse(TxtQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (!int.TryParse(TxtMinQuantity.Text, out int minQuantity) || minQuantity < 0)
            {
                MessageBox.Show("Введите корректный минимальный запас", "Ошибка",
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
