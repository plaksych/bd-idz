using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using DatabaseIDZ.Data;
using DatabaseIDZ.Models;

namespace DatabaseIDZ.Windows
{
    public partial class BookingItemsWindow : Window
    {
        private TechServiceContext _context;
        private Booking _booking;

        public BookingItemsWindow(Booking booking)
        {
            _context = new TechServiceContext();
            InitializeComponent();
            _booking = booking;

            HeaderTextBlock.Text = $"Спецификация заказа №{_booking.IdBooking}";

            LoadCombos();
            LoadItems();

            // Check if booking is completed and disable edits
            if (_booking.StatusBooking?.Trim() == "Закончен")
            {
                DisableEdits();
            }
        }

        private void LoadCombos()
        {
            try
            {
                ServiceComboBox.ItemsSource = _context.Services.OrderBy(s => s.NameService).ToList();
                WorkerComboBox.ItemsSource = _context.Workers.OrderBy(w => w.FnWorker).ToList();
                DetailComboBox.ItemsSource = _context.Details.Where(d => d.AmountDetail > 0).OrderBy(d => d.NameDetail).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadItems()
        {
            try
            {
                // Load Provided Services
                var services = _context.ProvidedServices
                    .Include(p => p.IdServiceNavigation)
                    .Include(p => p.IdWorkerNavigation)
                    .Where(p => p.IdBooking == _booking.IdBooking)
                    .ToList();
                ProvidedServicesDataGrid.ItemsSource = services;

                // Load Used Details
                var details = _context.UsedDetails
                    .Include(u => u.IdDetailNavigation)
                    .Where(u => u.IdBooking == _booking.IdBooking)
                    .ToList();
                UsedDetailsDataGrid.ItemsSource = details;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки спецификаций: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DisableEdits()
        {
            ServiceComboBox.IsEnabled = false;
            WorkerComboBox.IsEnabled = false;
            ServiceQtyTextBox.IsEnabled = false;
            DetailComboBox.IsEnabled = false;
            DetailQtyTextBox.IsEnabled = false;
            
            // Note: button disable by Visibility or IsEnabled
            // Let's just disable buttons
            foreach (var child in FindLogicalChildren<Button>(this))
            {
                if (child.Content.ToString() != "Закрыть")
                {
                    child.IsEnabled = false;
                }
            }
        }

        private void AddService_Click(object sender, RoutedEventArgs e)
        {
            if (ServiceComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите услугу.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (WorkerComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите мастера.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(ServiceQtyTextBox.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Введите корректное количество.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var provided = new ProvidedService
                {
                    IdBooking = _booking.IdBooking,
                    IdService = (int)ServiceComboBox.SelectedValue,
                    IdWorker = (int)WorkerComboBox.SelectedValue,
                    AmountServiceProvided = qty
                };

                _context.ProvidedServices.Add(provided);
                _context.SaveChanges();
                
                LoadItems();
                ServiceQtyTextBox.Text = "1";
            }
            catch (Exception ex)
            {
                // Trigger 2 will throw error if booking is closed
                MessageBox.Show($"Ошибка добавления услуги: {ex.InnerException?.Message ?? ex.Message}", "Ошибка БЛ/Триггера", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteService_Click(object sender, RoutedEventArgs e)
        {
            var selected = ProvidedServicesDataGrid.SelectedItem as ProvidedService;
            if (selected != null)
            {
                try
                {
                    _context.ProvidedServices.Remove(selected);
                    _context.SaveChanges();
                    LoadItems();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления услуги: {ex.InnerException?.Message ?? ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void AddDetail_Click(object sender, RoutedEventArgs e)
        {
            if (DetailComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите деталь.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(DetailQtyTextBox.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Введите корректное количество.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Fetch detail to check stock in C# before database triggers it
                int detailId = (int)DetailComboBox.SelectedValue;
                var detail = _context.Details.Find(detailId);
                if (detail != null && detail.AmountDetail < qty)
                {
                    MessageBox.Show($"Недостаточно деталей на складе!\nВ наличии: {detail.AmountDetail}, запрошено: {qty}", "Валидация остатков", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var used = new UsedDetail
                {
                    IdBooking = _booking.IdBooking,
                    IdDetail = detailId,
                    AmountUsedDetail = qty
                };

                _context.UsedDetails.Add(used);
                _context.SaveChanges();

                // Reload combos to update available detail amounts
                LoadCombos();
                LoadItems();
                DetailQtyTextBox.Text = "1";
            }
            catch (Exception ex)
            {
                // Trigger 1 will throw error if stock check fails
                MessageBox.Show($"Ошибка добавления детали: {ex.InnerException?.Message ?? ex.Message}", "Ошибка БЛ/Триггера", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteDetail_Click(object sender, RoutedEventArgs e)
        {
            var selected = UsedDetailsDataGrid.SelectedItem as UsedDetail;
            if (selected != null)
            {
                try
                {
                    // Restoring stock amount (handled by trigger or manually in DB, but let's delete used detail)
                    _context.UsedDetails.Remove(selected);
                    _context.SaveChanges();
                    
                    LoadCombos();
                    LoadItems();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления детали: {ex.InnerException?.Message ?? ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // Helper to disable child controls
        private static System.Collections.Generic.IEnumerable<T> FindLogicalChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                foreach (object rawChild in LogicalTreeHelper.GetChildren(depObj))
                {
                    if (rawChild is DependencyObject child)
                    {
                        if (child is T t)
                        {
                            yield return t;
                        }

                        foreach (T childOfChild in FindLogicalChildren<T>(child))
                        {
                            yield return childOfChild;
                        }
                    }
                }
            }
        }
    }
}
