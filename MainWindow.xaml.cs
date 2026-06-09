using System.Windows;
using DatabaseIDZ.Views;

namespace DatabaseIDZ
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
            // Set initial content view
            MainContentControl.Content = new BookingView();
        }

        private void Navigation_Checked(object sender, RoutedEventArgs e)
        {
            if (MainContentControl == null) return;

            if (NavBookings.IsChecked == true)
            {
                MainContentControl.Content = new BookingView();
            }
            else if (NavClients.IsChecked == true)
            {
                MainContentControl.Content = new ClientView();
            }
            else if (NavServices.IsChecked == true)
            {
                MainContentControl.Content = new ServiceView();
            }
            else if (NavReports.IsChecked == true)
            {
                MainContentControl.Content = new ReportView();
            }
        }
    }
}