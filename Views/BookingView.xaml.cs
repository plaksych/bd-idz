using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using DatabaseIDZ.Data;
using DatabaseIDZ.Models;
using DatabaseIDZ.Windows;

namespace DatabaseIDZ.Views
{
    public partial class BookingView : UserControl
    {
        private TechServiceContext _context;

        public BookingView()
        {
            _context = new TechServiceContext();
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            if (BookingsDataGrid == null || _context == null) return;
            try
            {
                var query = _context.Bookings
                    .Include(b => b.IdClientNavigation)
                    .Include(b => b.IdEquipNavigation)
                    .Include(b => b.IdManagerNavigation)
                    .Include(b => b.Bills)
                    .OrderByDescending(b => b.DateRequest)
                    .AsQueryable();

                // Search filter (client name or equipment name)
                if (SearchTextBox != null && !string.IsNullOrWhiteSpace(SearchTextBox.Text))
                {
                    string search = SearchTextBox.Text.ToLower();
                    query = query.Where(b => 
                        b.IdClientNavigation.FnClient.ToLower().Contains(search) || 
                        b.IdEquipNavigation.NameEquip.ToLower().Contains(search)
                    );
                }

                // Status filter
                if (StatusComboBox != null && StatusComboBox.SelectedIndex > 0)
                {
                    string status = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
                    query = query.Where(b => b.StatusBooking == status);
                }

                BookingsDataGrid.ItemsSource = query.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = string.Empty;
            StatusComboBox.SelectedIndex = 0;
            LoadData();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            _context = new TechServiceContext(); // refresh context
            LoadData();
        }

        private void BookingsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedBooking = BookingsDataGrid.SelectedItem as Booking;
            if (selectedBooking != null)
            {
                SelectedBookingInfoText.Text = $"{selectedBooking.IdClientNavigation.FnClient} - {selectedBooking.IdEquipNavigation.NameEquip}";
                SelectedBookingInfoText.Foreground = (System.Windows.Media.Brush)FindResource("TextPrimaryBrush");
                
                ManageItemsBtn.IsEnabled = true;
                EditBookingBtn.IsEnabled = true;
                DeleteBookingBtn.IsEnabled = true;
                
                // If booking is already closed, disable stored procedure trigger
                if (selectedBooking.StatusBooking?.Trim() == "Закончен")
                {
                    CloseBookingBtn.IsEnabled = false;
                }
                else
                {
                    CloseBookingBtn.IsEnabled = true;
                }
            }
            else
            {
                SelectedBookingInfoText.Text = "Выберите заказ из списка...";
                SelectedBookingInfoText.Foreground = (System.Windows.Media.Brush)FindResource("TextMutedBrush");
                
                ManageItemsBtn.IsEnabled = false;
                CloseBookingBtn.IsEnabled = false;
                EditBookingBtn.IsEnabled = false;
                DeleteBookingBtn.IsEnabled = false;
            }
        }

        private void AddBooking_Click(object sender, RoutedEventArgs e)
        {
            var win = new BookingEditWindow(null);
            if (win.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void EditBooking_Click(object sender, RoutedEventArgs e)
        {
            var selectedBooking = BookingsDataGrid.SelectedItem as Booking;
            if (selectedBooking != null)
            {
                var win = new BookingEditWindow(selectedBooking);
                if (win.ShowDialog() == true)
                {
                    LoadData();
                }
            }
        }

        private void DeleteBooking_Click(object sender, RoutedEventArgs e)
        {
            var selectedBooking = BookingsDataGrid.SelectedItem as Booking;
            if (selectedBooking != null)
            {
                var result = MessageBox.Show(
                    $"Вы действительно хотите удалить заказ клиента {selectedBooking.IdClientNavigation.FnClient}?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        // Remove dependent items if any or handle FK constraints
                        var provided = _context.ProvidedServices.Where(p => p.IdBooking == selectedBooking.IdBooking);
                        _context.ProvidedServices.RemoveRange(provided);

                        var details = _context.UsedDetails.Where(u => u.IdBooking == selectedBooking.IdBooking);
                        _context.UsedDetails.RemoveRange(details);

                        var bills = _context.Bills.Where(b => b.IdBooking == selectedBooking.IdBooking);
                        _context.Bills.RemoveRange(bills);

                        _context.Bookings.Remove(selectedBooking);
                        _context.SaveChanges();
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void ManageItems_Click(object sender, RoutedEventArgs e)
        {
            var selectedBooking = BookingsDataGrid.SelectedItem as Booking;
            if (selectedBooking != null)
            {
                var win = new BookingItemsWindow(selectedBooking);
                win.ShowDialog();
                LoadData();
            }
        }

        private void CloseBooking_Click(object sender, RoutedEventArgs e)
        {
            var selectedBooking = BookingsDataGrid.SelectedItem as Booking;
            if (selectedBooking != null)
            {
                var result = MessageBox.Show(
                    "Вы хотите закрыть этот заказ и выставить счет? Будет вызвана хранимая процедура close_booking_and_bill.",
                    "Закрытие заказа",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        // Call local stored procedure via raw sql
                        _context.Database.ExecuteSqlRaw("CALL close_booking_and_bill({0})", selectedBooking.IdBooking);
                        
                        // Reload data to get updated status and generated bill
                        _context = new TechServiceContext();
                        LoadData();
                        
                        // Show the generated invoice details
                        var updatedBooking = _context.Bookings
                            .Include(b => b.IdClientNavigation)
                            .Include(b => b.IdEquipNavigation)
                            .Include(b => b.Bills)
                            .FirstOrDefault(b => b.IdBooking == selectedBooking.IdBooking);

                        if (updatedBooking != null && updatedBooking.Bills.Any())
                        {
                            var bill = updatedBooking.Bills.First();
                            MessageBox.Show(
                                $"Заказ №{updatedBooking.IdBooking} успешно закрыт!\n\n" +
                                $"Клиент: {updatedBooking.IdClientNavigation.FnClient}\n" +
                                $"Оборудование: {updatedBooking.IdEquipNavigation.NameEquip}\n" +
                                $"Выставлен счет от: {bill.DateBill:dd.MM.yyyy}\n" +
                                $"Сумма к оплате: {bill.PayBill}\n\n" +
                                "Счет успешно зафиксирован в базе данных.",
                                "Счет сформирован",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information
                            );
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при закрытии заказа через хранимую процедуру: {ex.Message}", "Ошибка выполнения", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}
