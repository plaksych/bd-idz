using System;
using System.Windows;
using DatabaseIDZ.Data;
using DatabaseIDZ.Models;

namespace DatabaseIDZ.Windows
{
    public partial class ServiceEditWindow : Window
    {
        private TechServiceContext _context;

        public ServiceEditWindow()
        {
            _context = new TechServiceContext();
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string priceStr = PriceTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название услуги.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(priceStr, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную стоимость.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var service = new Service
                {
                    NameService = name,
                    PriceService = price
                };

                _context.Services.Add(service);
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
