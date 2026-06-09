using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DatabaseIDZ.Data;
using DatabaseIDZ.Models;
using DatabaseIDZ.Windows;

namespace DatabaseIDZ.Views
{
    public partial class ServiceView : UserControl
    {
        private TechServiceContext _context;

        public ServiceView()
        {
            _context = new TechServiceContext();
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            if (ServicesDataGrid == null || DetailsDataGrid == null || _context == null) return;
            try
            {
                ServicesDataGrid.ItemsSource = _context.Services.OrderBy(s => s.NameService).ToList();
                DetailsDataGrid.ItemsSource = _context.Details.OrderBy(d => d.NameDetail).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке справочников: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddService_Click(object sender, RoutedEventArgs e)
        {
            var win = new ServiceEditWindow();
            if (win.ShowDialog() == true)
            {
                _context = new TechServiceContext();
                LoadData();
            }
        }

        private void DeleteService_Click(object sender, RoutedEventArgs e)
        {
            var selected = ServicesDataGrid.SelectedItem as Service;
            if (selected != null)
            {
                bool isUsed = _context.ProvidedServices.Any(p => p.IdService == selected.IdService);
                if (isUsed)
                {
                    MessageBox.Show("Невозможно удалить услугу, так как она уже использовалась в заказах.", "Запрещено", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show($"Удалить услугу '{selected.NameService}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _context.Services.Remove(selected);
                        _context.SaveChanges();
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void AddDetail_Click(object sender, RoutedEventArgs e)
        {
            var win = new DetailEditWindow();
            if (win.ShowDialog() == true)
            {
                _context = new TechServiceContext();
                LoadData();
            }
        }

        private void DeleteDetail_Click(object sender, RoutedEventArgs e)
        {
            var selected = DetailsDataGrid.SelectedItem as Detail;
            if (selected != null)
            {
                bool isUsed = _context.UsedDetails.Any(u => u.IdDetail == selected.IdDetail);
                if (isUsed)
                {
                    MessageBox.Show("Невозможно удалить деталь, так как она уже использовалась в заказах.", "Запрещено", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show($"Удалить деталь '{selected.NameDetail}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _context.Details.Remove(selected);
                        _context.SaveChanges();
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}
