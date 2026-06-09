using System;
using System.Windows;
using DatabaseIDZ.Data;
using DatabaseIDZ.Models;

namespace DatabaseIDZ.Windows
{
    public partial class EquipEditWindow : Window
    {
        private TechServiceContext _context;
        private int _clientId;
        private ClientEquip _equip;

        public EquipEditWindow(int clientId, ClientEquip equip)
        {
            _context = new TechServiceContext();
            InitializeComponent();
            _clientId = clientId;
            _equip = equip;

            if (_equip != null)
            {
                TitleText.Text = "Изменить оборудование";
                NameTextBox.Text = _equip.NameEquip;
                SnTextBox.Text = _equip.SnEquip;
                DescTextBox.Text = _equip.DescriptionEquip;
            }
            else
            {
                TitleText.Text = "Новое оборудование";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string sn = SnTextBox.Text.Trim();
            string desc = DescTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название оборудования.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(sn))
            {
                MessageBox.Show("Введите серийный номер.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                bool isNew = _equip == null;
                if (isNew)
                {
                    _equip = new ClientEquip();
                }

                _equip.IdClient = _clientId;
                _equip.NameEquip = name;
                _equip.SnEquip = sn;
                _equip.DescriptionEquip = desc;

                if (isNew)
                {
                    _context.ClientEquips.Add(_equip);
                }
                else
                {
                    _context.ClientEquips.Update(_equip);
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
