using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Reserva_Hoteles
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DataTable bookingsActiveTable;

        private string roomId;
        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            DataBaseConnection.LoadClientData(dataGridClients);
            DataBaseConnection.LoadRoomData(dataGridRooms);
            FilterActiveBookings();
        }

        private void AddClient_Click(object sender, RoutedEventArgs e)
        {
            AddClient addClient = new AddClient();
            addClient.ShowDialog();
            DataBaseConnection.LoadClientData(dataGridClients);
        }

        private void DoReserve_Click(object sender, RoutedEventArgs e)
        {
            BookWindow bookWindow = new BookWindow();
            bookWindow.ShowDialog();
            DataBaseConnection.LoadBookingData(dataGridActiveBookings);
            DataBaseConnection.LoadRoomData(dataGridRooms);
        }

        private void OnlyNumber_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !int.TryParse(e.Text, out _);
        }

        private void OnlyNumber_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Back || e.Key == Key.Delete || e.Key == Key.Tab)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = !char.IsDigit((char)KeyInterop.VirtualKeyFromKey(e.Key));
            }
        }

        private void FilterActiveBookings()
        {
            DataBaseConnection.LoadBookingData(dataGridActiveBookings);
            bookingsActiveTable = DataBaseConnection.booksData;
            ReplaceActiveBookinTable($"room_isAvaible = 1");
        }
        private void ClientName_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(ClientName.Text))
            {
                ReplaceActiveBookinTable($"client_name like '%{ClientName.Text}%'");
                return;
            }
            FilterActiveBookings();
        }
        private void RoomNumber_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(RoomNumber.Text))
            {
                ReplaceActiveBookinTable($"convert(room_number, 'System.String') like '%{RoomNumber.Text}%'");
                return;
            }
            FilterActiveBookings();
        }
        private void ReplaceActiveBookinTable(string select)
        {
            if (bookingsActiveTable == null || bookingsActiveTable.Rows.Count <= 1)
            {
                FilterActiveBookings();
            }

            DataTable auxTable = bookingsActiveTable.Clone();
            DataRow[] filterData;

            filterData = bookingsActiveTable.Select(select);

            if (!filterData.Any())
            {
                FilterActiveBookings();
                return;
            }

            foreach (DataRow filterDataRow in filterData)
            {
                auxTable.ImportRow(filterDataRow);
            }
            bookingsActiveTable = auxTable;
            dataGridActiveBookings.ItemsSource = bookingsActiveTable.DefaultView;
        }

        private void dataGridBookings_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridActiveBookings.SelectedItems.Count <= 0)
            {
                return;
            }

            DataRowView selectedBook = (DataRowView)dataGridActiveBookings.SelectedItem;

            if (selectedBook == null)
            {
                return;
            }

            roomId = selectedBook["room_id"].ToString();
        }

        private void Checkout_Click(object sender, RoutedEventArgs e)
        {
            if (roomId == null)
            {
                return;
            }

            DataBaseConnection.RoomAvaibleUpdate(roomId, "0");
            MessageBox.Show("CheckOut Realizado de manera correcta");
            FilterActiveBookings();
        }

        private void DelClient_Click(object sender, RoutedEventArgs e)
        {
            DelClient delClient = new DelClient();
            delClient.ShowDialog();
            DataBaseConnection.LoadClientData(dataGridClients);
        }

        private void Modify_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridActiveBookings.SelectedItems.Count <= 0)
            {
                return;
            }

            DataRowView selectedBook = (DataRowView)dataGridActiveBookings.SelectedItem;

            if (selectedBook == null)
            {
                return;
            }

            ModifyBooking modBooking = new ModifyBooking(selectedBook);
            modBooking.ShowDialog();
            FilterActiveBookings();
        }
    }
}
