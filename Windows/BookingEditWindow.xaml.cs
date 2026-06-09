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
                ClientComboBox.SelectedValue = _booking.IdClient;
                
                // Load equipment specifically for this client first
                LoadClientEquipment(_booking.IdClient);
                EquipComboBox.SelectedValue = _booking.IdEquip;
                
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
                ClientComboBox.ItemsSource = _context.Clients.OrderBy(c => c.FnClient).ToList();
                ManagerComboBox.ItemsSource = _context.Managers.OrderBy(m => m.FnManaged).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadClientEquipment(int clientId)
        {
            try
            {
                EquipComboBox.ItemsSource = _context.ClientEquips.Where(eq => eq.IdClient == clientId).OrderBy(eq => eq.NameEquip).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки оборудования: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClientComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ClientComboBox.SelectedValue is int clientId)
            {
                LoadClientEquipment(clientId);
            }
            else
            {
                EquipComboBox.ItemsSource = null;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (ClientComboBox.SelectedValue == null)
            {
                MessageBox.Show("Пожалуйста, выберите клиента.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (EquipComboBox.SelectedValue == null)
            {
                MessageBox.Show("Пожалуйста, выберите оборудование.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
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
                bool isNew = _booking == null;
                if (isNew)
                {
                    _booking = new Booking();
                }

                _booking.IdClient = (int)ClientComboBox.SelectedValue;
                _booking.IdEquip = (int)EquipComboBox.SelectedValue;
                _booking.IdManager = (int)ManagerComboBox.SelectedValue;
                _booking.DateRequest = DateOnly.FromDateTime(RequestDatePicker.SelectedDate.Value);
                _booking.StatusBooking = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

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
