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
    public partial class ClientView : UserControl
    {
        private TechServiceContext _context;

        public ClientView()
        {
            _context = new TechServiceContext();
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients()
        {
            if (ClientsDataGrid == null || _context == null) return;
            try
            {
                var query = _context.Clients.OrderBy(c => c.FnClient).AsQueryable();

                if (ClientSearchTextBox != null && !string.IsNullOrWhiteSpace(ClientSearchTextBox.Text))
                {
                    string search = ClientSearchTextBox.Text.ToLower();
                    query = query.Where(c => c.FnClient.ToLower().Contains(search) || c.NumberClient.Contains(search));
                }

                ClientsDataGrid.ItemsSource = query.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке клиентов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClientSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadClients();
        }

        private void ClientsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedClient = ClientsDataGrid.SelectedItem as Client;
            if (selectedClient != null)
            {
                SelectedClientNameText.Text = selectedClient.FnClient;
                SelectedClientPhoneText.Text = $"Тел: {selectedClient.NumberClient}";
                EquipActionsPanel.Visibility = Visibility.Visible;
                LoadEquipment(selectedClient.IdClient);
            }
            else
            {
                SelectedClientNameText.Text = "Клиент не выбран";
                SelectedClientPhoneText.Text = "-";
                EquipActionsPanel.Visibility = Visibility.Collapsed;
                EquipDataGrid.ItemsSource = null;
                NoEquipMsg.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadEquipment(int clientId)
        {
            try
            {
                var equips = _context.ClientEquips.Where(eq => eq.IdClient == clientId).ToList();
                EquipDataGrid.ItemsSource = equips;

                if (equips.Any())
                {
                    NoEquipMsg.Visibility = Visibility.Collapsed;
                }
                else
                {
                    NoEquipMsg.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке оборудования: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddClient_Click(object sender, RoutedEventArgs e)
        {
            var win = new ClientEditWindow(null);
            if (win.ShowDialog() == true)
            {
                LoadClients();
            }
        }

        private void DeleteClient_Click(object sender, RoutedEventArgs e)
        {
            var selectedClient = ClientsDataGrid.SelectedItem as Client;
            if (selectedClient != null)
            {
                // Check if client has active bookings
                bool hasBookings = _context.Bookings.Any(b => b.IdClient == selectedClient.IdClient);
                if (hasBookings)
                {
                    MessageBox.Show(
                        "Невозможно удалить клиента, так как у него есть зарегистрированные заказы.", 
                        "Запрещено", 
                        MessageBoxButton.OK, 
                        MessageBoxImage.Warning
                    );
                    return;
                }

                var result = MessageBox.Show(
                    $"Удалить клиента {selectedClient.FnClient} и все его оборудование?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var equips = _context.ClientEquips.Where(eq => eq.IdClient == selectedClient.IdClient);
                        _context.ClientEquips.RemoveRange(equips);
                        _context.Clients.Remove(selectedClient);
                        _context.SaveChanges();
                        LoadClients();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении клиента: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void AddEquip_Click(object sender, RoutedEventArgs e)
        {
            var selectedClient = ClientsDataGrid.SelectedItem as Client;
            if (selectedClient != null)
            {
                var win = new EquipEditWindow(selectedClient.IdClient, null);
                if (win.ShowDialog() == true)
                {
                    LoadEquipment(selectedClient.IdClient);
                }
            }
        }

        private void EditEquip_Click(object sender, RoutedEventArgs e)
        {
            var selectedClient = ClientsDataGrid.SelectedItem as Client;
            var selectedEquip = EquipDataGrid.SelectedItem as ClientEquip;
            if (selectedClient != null && selectedEquip != null)
            {
                var win = new EquipEditWindow(selectedClient.IdClient, selectedEquip);
                if (win.ShowDialog() == true)
                {
                    LoadEquipment(selectedClient.IdClient);
                }
            }
        }

        private void DeleteEquip_Click(object sender, RoutedEventArgs e)
        {
            var selectedClient = ClientsDataGrid.SelectedItem as Client;
            var selectedEquip = EquipDataGrid.SelectedItem as ClientEquip;
            if (selectedClient != null && selectedEquip != null)
            {
                // Check if equipment is used in bookings
                bool hasBookings = _context.Bookings.Any(b => b.IdEquip == selectedEquip.IdEquip);
                if (hasBookings)
                {
                    MessageBox.Show(
                        "Невозможно удалить оборудование, так как по нему оформлены заказы.", 
                        "Запрещено", 
                        MessageBoxButton.OK, 
                        MessageBoxImage.Warning
                    );
                    return;
                }

                var result = MessageBox.Show(
                    $"Удалить оборудование {selectedEquip.NameEquip}?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _context.ClientEquips.Remove(selectedEquip);
                        _context.SaveChanges();
                        LoadEquipment(selectedClient.IdClient);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void EquipDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // selection logic if needed
        }
    }
}
