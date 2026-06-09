using System;
using System.Windows;
using DatabaseIDZ.Data;
using DatabaseIDZ.Models;

namespace DatabaseIDZ.Windows
{
    public partial class DetailEditWindow : Window
    {
        private TechServiceContext _context;

        public DetailEditWindow()
        {
            _context = new TechServiceContext();
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string priceStr = PriceTextBox.Text.Trim();
            string qtyStr = QtyTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название детали.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(priceStr, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(qtyStr, out int qty) || qty < 0)
            {
                MessageBox.Show("Введите корректное количество.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var detail = new Detail
                {
                    NameDetail = name,
                    PriceDetail = price,
                    AmountDetail = qty
                };

                _context.Details.Add(detail);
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
