using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DatabaseIDZ.Data;
using DatabaseIDZ.Models;

namespace DatabaseIDZ.Windows
{
    public partial class BookingEditWindow : Window
    {
        private TechServiceContext _context;
        private Booking _booking;

        public BookingEditWindow(Booking booking)
        {
            _context = new TechServiceContext();
            InitializeComponent();
            _booking = booking;

            LoadCombos();

            if (_booking != null)
            {
                TitleTextBlock.Text = $"Редактирование заказа №{_booking.IdBooking}";
                ClientTextBox.Text = _booking.IdClientNavigation?.FnClient;
                PhoneTextBox.Text = _booking.IdClientNavigation?.NumberClient;
                EquipTextBox.Text = _booking.IdEquipNavigation?.NameEquip;
                ManagerComboBox.SelectedValue = _booking.IdManager;
                
                // Map DateOnly to DateTime
                if (_booking.DateRequest.HasValue)
                {
                    RequestDatePicker.SelectedDate = _booking.DateRequest.Value.ToDateTime(TimeOnly.MinValue);
                }

                // Map status
                string status = _booking.StatusBooking?.Trim();
                if (status == "В процессе") StatusComboBox.SelectedIndex = 0;
                else if (status == "Закончен") StatusComboBox.SelectedIndex = 1;
            }
            else
            {
                TitleTextBlock.Text = "Новый заказ";
                RequestDatePicker.SelectedDate = DateTime.Today;
                StatusComboBox.SelectedIndex = 0;
            }
        }

        private void LoadCombos()
        {
            try
            {
                ManagerComboBox.ItemsSource = _context.Managers.OrderBy(m => m.FnManaged).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string typedClientName = ClientTextBox.Text?.Trim();
            string typedPhone = PhoneTextBox.Text?.Trim();
            string typedEquipName = EquipTextBox.Text?.Trim();

            if (string.IsNullOrWhiteSpace(typedClientName))
            {
                MessageBox.Show("Пожалуйста, введите ФИО клиента.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(typedPhone))
            {
                MessageBox.Show("Пожалуйста, введите номер телефона клиента.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(typedEquipName))
            {
                MessageBox.Show("Пожалуйста, введите название оборудования.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (ManagerComboBox.SelectedValue == null)
            {
                MessageBox.Show("Пожалуйста, выберите менеджера.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (RequestDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Пожалуйста, выберите дату приема.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Find or create Client
                var client = _context.Clients.FirstOrDefault(c => c.FnClient.ToLower() == typedClientName.ToLower());
                if (client == null)
                {
                    client = new Client 
                    { 
                        FnClient = typedClientName, 
                        NumberClient = typedPhone
                    };
                    _context.Clients.Add(client);
                }
                else
                {
                    // Update phone number if it changed
                    client.NumberClient = typedPhone;
                    _context.Clients.Update(client);
                }
                _context.SaveChanges(); // Persist client changes

                // Find or create Equipment for this Client
                var equip = _context.ClientEquips.FirstOrDefault(eq => eq.IdClient == client.IdClient && eq.NameEquip.ToLower() == typedEquipName.ToLower());
                if (equip == null)
                {
                    equip = new ClientEquip
                    {
                        IdClient = client.IdClient,
                        NameEquip = typedEquipName,
                        SnEquip = "Б/Н", // Default serial number
                        DescriptionEquip = "Ремонт оборудования" // Default description
                    };
                    _context.ClientEquips.Add(equip);
                    _context.SaveChanges(); // Persist to get ID
                }

                bool isNew = _booking == null;
                if (isNew)
                {
                    _booking = new Booking();
                }

                _booking.IdClient = client.IdClient;
                _booking.IdEquip = equip.IdEquip;
                _booking.IdManager = (int)ManagerComboBox.SelectedValue;
                _booking.DateRequest = DateOnly.FromDateTime(RequestDatePicker.SelectedDate.Value);
                _booking.StatusBooking = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

                // Nullify navigation properties to prevent EF Core tracking conflicts
                _booking.IdClientNavigation = null;
                _booking.IdEquipNavigation = null;
                _booking.IdManagerNavigation = null;

                if (isNew)
                {
                    _context.Bookings.Add(_booking);
                }
                else
                {
                    _context.Bookings.Update(_booking);
                }

                _context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
