using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Reserva_Hoteles
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class AddClient : Window
    {   
        private string emailPattern = @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$";

        public AddClient()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if(ClientName.Text.Length <= 0)
            {
                MessageBox.Show("Nombre no valido");
                return;
            }
            if (ClientSurname.Text.Length <= 0)
            {
                MessageBox.Show("Apellido no valido");
                return;
            }
            if (DataBaseConnection.CheckClient(ClientName.Text, ClientSurname.Text))
            {
                MessageBox.Show("El Cliente ya existe");
                return;
            }
            if (ClientEmail.Text.Length <= 0 || !Regex.IsMatch(ClientEmail.Text, emailPattern))
            {
                MessageBox.Show("El email no es valido");
                return;
            }

            if(DataBaseConnection.InsertClient(ClientName.Text, ClientSurname.Text, ClientEmail.Text))
            {
                MessageBox.Show("Insertado de manera correcta");
                this.DialogResult = true;
                this.Close();
            }
        }
    }
}
