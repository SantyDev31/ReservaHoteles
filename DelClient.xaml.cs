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
    public partial class DelClient : Window
    {
        private string client_id;
        private string client_name;
        private string client_surname;
        private string client_email;

        private DataTable suggestedClients;

        public DelClient()
        {
            InitializeComponent();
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

        private void BaseClientsTable()
        {
            suggestedClients = DataBaseConnection.clientsData;
            dataGridSuggestedClient.ItemsSource = suggestedClients.DefaultView;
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

        private void DelClient_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(client_id))
            {
                return;
            }
            if (!DataBaseConnection.CheckClient(client_id))
            {
                return;
            }
            if (DataBaseConnection.DeleteClient(client_id))
            {
                MessageBox.Show("Usuario eliminado de manera correcta");
                this.DialogResult = true;
                this.Close();
            }
        }
    }
}
