using System;
using System.Windows;
using DatabaseIDZ.Data;
using DatabaseIDZ.Models;

namespace DatabaseIDZ.Windows
{
    public partial class ClientEditWindow : Window
    {
        private TechServiceContext _context;
        private Client _client;

        public ClientEditWindow(Client client)
        {
            _context = new TechServiceContext();
            InitializeComponent();
            _client = client;

            if (_client != null)
            {
                TitleText.Text = "Редактирование клиента";
                NameTextBox.Text = _client.FnClient;
                PhoneTextBox.Text = _client.NumberClient;
            }
            else
            {
                TitleText.Text = "Новый клиент";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите ФИО клиента.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Введите номер телефона.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                bool isNew = _client == null;
                if (isNew)
                {
                    _client = new Client();
                }

                _client.FnClient = name;
                _client.NumberClient = phone;

                if (isNew)
                {
                    _context.Clients.Add(_client);
                }
                else
                {
                    _context.Clients.Update(_client);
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
