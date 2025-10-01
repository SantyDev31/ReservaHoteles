using System;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Reserva_Hoteles
{
    /// <summary>
    /// Interaction logic for BookWindow.xaml
    /// </summary>
    public partial class BookWindow : Window
    {
        private string client_id;
        private string client_name;
        private string client_surname;
        private string client_email;

        private string room_id;

        private DataTable suggestedClients;
        private DataTable suggestedRooms;

        public BookWindow()
        {
            InitializeComponent();
            BaseRoomsTable();
            BaseClientsTable();
        }

        private void BookIdClient_TextChanged(object sender, TextChangedEventArgs e)
        {
            client_id = BookIdClient.Text;
            if (!string.IsNullOrEmpty(client_id))
            {
                ReplaceClientDataTable($"convert(client_id, 'System.String') like '%{client_id}%'");
                return;
            }
            BaseClientsTable();
        }

        private void BookNameClient_TextChanged(object sender, TextChangedEventArgs e)
        {
            client_name = BookNameClient.Text;
            if (!string.IsNullOrEmpty(client_name))
            {
                ReplaceClientDataTable($"client_name like '%{client_name}%'");
                return;
            }
            BaseClientsTable();
        }

        private void BookSurnameClient_TextChanged(object sender, TextChangedEventArgs e)
        {
            client_surname = BookSurnameClient.Text;
            if (!string.IsNullOrEmpty(client_surname))
            {
                ReplaceClientDataTable($"client_surname like '%{client_surname}%'");
                return;
            }
            BaseClientsTable();
        }

        private void BookEmailClient_TextChanged(object sender, TextChangedEventArgs e)
        {
            client_email = BookEmailClient.Text;
            if (!string.IsNullOrEmpty(client_email))
            {
                ReplaceClientDataTable($"client_email like '%{client_email}%'");
                return;
            }
            BaseClientsTable();
        }

        private void dataGridSuggestedClient_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridSuggestedClient.SelectedItems.Count <= 0)
            {
                return;
            }

            DataRowView selectedClient = (DataRowView)dataGridSuggestedClient.SelectedItem;

            if (selectedClient == null)
            {
                return;
            }

            client_id = selectedClient["client_id"].ToString();
            client_name = selectedClient["client_name"].ToString();
            client_surname = selectedClient["client_surname"].ToString();
            client_email = selectedClient["client_email"].ToString();

            BookIdClient.TextChanged -= BookIdClient_TextChanged;
            BookNameClient.TextChanged -= BookNameClient_TextChanged;
            BookSurnameClient.TextChanged -= BookSurnameClient_TextChanged;
            BookEmailClient.TextChanged -= BookEmailClient_TextChanged;

            BookIdClient.Text = client_id;
            BookNameClient.Text = client_name;
            BookSurnameClient.Text = client_surname;
            BookEmailClient.Text = client_email;

            BookIdClient.TextChanged += BookIdClient_TextChanged;
            BookNameClient.TextChanged += BookNameClient_TextChanged;
            BookSurnameClient.TextChanged += BookSurnameClient_TextChanged;
            BookEmailClient.TextChanged += BookEmailClient_TextChanged;
        }

        private void ReplaceClientDataTable(string select)
        {
            if(suggestedClients == null || suggestedClients.Rows.Count <= 1)
            {
                BaseClientsTable();
            }

            DataTable auxTable = suggestedClients.Clone();
            DataRow[] filterData;

            filterData = suggestedClients.Select(select);

            if (!filterData.Any())
            {
                BaseClientsTable();
                return;
            }

            foreach (DataRow filterDataRow in filterData)
            {
                auxTable.ImportRow(filterDataRow);
            }
            suggestedClients = auxTable;
            dataGridSuggestedClient.ItemsSource = suggestedClients.DefaultView;
        }

        private void ReplaceRoomsDataTable(string select)
        {
            if (suggestedRooms == null || suggestedRooms.Rows.Count <= 1)
            {
                BaseRoomsTable();
            }

            DataTable auxTable = suggestedRooms.Clone();
            DataRow[] filterData;

            filterData = suggestedRooms.Select(select);

            if (!filterData.Any())
            {
                BaseRoomsTable();
                return;
            }

            foreach (DataRow filterDataRow in filterData)
            {
                auxTable.ImportRow(filterDataRow);
            }
            suggestedRooms = auxTable;
            dataGridSuggestRooms.ItemsSource = suggestedRooms.DefaultView;
        }

        private void BaseClientsTable()
        {
            suggestedClients = DataBaseConnection.clientsData;
            dataGridSuggestedClient.ItemsSource = suggestedClients.DefaultView;
        }

        private void BaseRoomsTable()
        {
            suggestedRooms = DataBaseConnection.roomsData;
            ReplaceRoomsDataTable("room_isAvaible = 1");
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

        private void AddBooking(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(client_id))
            {
                return;
            }
            if (string.IsNullOrEmpty(PeopleAmount.Text))
            {
                return;
            }
            if (string.IsNullOrEmpty(room_id))
            {
                return;
            }
            if (CheckDates())
            {
                return;
            }

            if (!DataBaseConnection.CheckClient(room_id))
            {
                return;
            }
            if (!DataBaseConnection.CheckRoom(room_id))
            {
                return;
            }

            if (DataBaseConnection.InsertBooking(client_id, room_id, PeopleAmount.Text,dpStartDate.SelectedDate.Value, dpEndDate.SelectedDate.Value))
            {
                DataBaseConnection.RoomAvaibleUpdate(room_id, "0");
                MessageBox.Show("Reserva Realizada de manera correcta");
                this.DialogResult = true;
                this.Close();
            }
        }

        private void dataGridSuggestRooms_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridSuggestRooms.SelectedItems.Count <= 0)
            {
                return;
            }

            DataRowView selectedRooms = (DataRowView)dataGridSuggestRooms.SelectedItem;

            if (selectedRooms == null)
            {
                return;
            }

            room_id = selectedRooms["room_id"].ToString();
        }

        private bool CheckDates()
        {
            if(dpStartDate == null || dpEndDate == null)
            {
                return true;
            }

            DateTime startDate = dpStartDate.SelectedDate.Value;
            DateTime endDate = dpEndDate.SelectedDate.Value;

            if (startDate > endDate)
            {
                return true;
            }

            return false;
        }
    }
}
