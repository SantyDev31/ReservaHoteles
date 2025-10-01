using System;
using System.Collections.Generic;
using System.Data;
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
    public partial class ModifyBooking : Window
    {
        private string roomId;

        private DataRowView selectedBook;
        private DataTable RoomsTable;
        public ModifyBooking(DataRowView selectedBook)
        {
            InitializeComponent();
            BaseRoomsTable();
            this.selectedBook = selectedBook;
        }

        private void ModifyBook_Click(object sender, RoutedEventArgs e)
        {
            var updateParamers = new Dictionary<string, object>();

            if (!string.IsNullOrEmpty(roomId))
            {
                updateParamers.Add("book_room", roomId);
            }

            if (!string.IsNullOrEmpty(newBookPeople.Text))
            {
                updateParamers.Add("book_people", newBookPeople.Text);
            }

            if (CheckDates())
            {
                MessageBox.Show("Fechas Introducidas no validas");
                return;
            }
                
            if (!string.IsNullOrEmpty(dpNewStartDate.Text))
            {
                if (dpNewStartDate.SelectedDate.HasValue && ((DateTime)selectedBook["book_start_date"]) != dpNewStartDate.SelectedDate.Value.Date && dpNewStartDate.SelectedDate.Value < DateTime.Today)
                {
                    updateParamers.Add("book_start_date", dpNewStartDate.SelectedDate.Value);
                }
            }
            if (!string.IsNullOrEmpty(dpNewEndDate.Text))
            {
                if (dpNewEndDate.SelectedDate.HasValue && ((DateTime)selectedBook["book_start_date"]) != dpNewEndDate.SelectedDate.Value.Date && dpNewEndDate.SelectedDate.Value < DateTime.Today)
                {
                    updateParamers.Add("book_end_date", dpNewEndDate.SelectedDate.Value);
                }
            }

            if(updateParamers.Count <= 0 || updateParamers is null)
            {
                MessageBox.Show("Ningun dato a actualizar");
                return;
            }
           
            if (DataBaseConnection.UpdateBooking(selectedBook["book_id"].ToString(), updateParamers))
            {
                MessageBox.Show("Actualizacion realizada de manera correcta");
                this.DialogResult = true;
                this.Close();
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }

        private void OnlyNumber_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !int.TryParse(e.Text, out _);
        }

        private void ReplaceRoomsDataTable(string select)
        {
            if (RoomsTable == null || RoomsTable.Rows.Count <= 1)
            {
                BaseRoomsTable();
            }

            DataTable auxTable = RoomsTable.Clone();
            DataRow[] filterData;

            filterData = RoomsTable.Select(select);

            if (!filterData.Any())
            {
                return;
            }

            foreach (DataRow filterDataRow in filterData)
            {
                auxTable.ImportRow(filterDataRow);
            }
            RoomsTable = auxTable;
            dataGridRooms.ItemsSource = RoomsTable.DefaultView;
        }
        private void BaseRoomsTable()
        {
            RoomsTable = DataBaseConnection.roomsData;
            ReplaceRoomsDataTable("room_isAvaible = 1");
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

        private void NewRoomNumber_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(newRoomNumber.Text))
            {
                ReplaceRoomsDataTable($"room_number like '%{newRoomNumber.Text}%'");
                return;
            }
            BaseRoomsTable();
        }

        private void dataGridRooms_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridRooms.SelectedItems.Count <= 0)
            {
                return;
            }

            DataRowView selectedRooms = (DataRowView)dataGridRooms.SelectedItem;

            if (selectedRooms == null)
            {
                return;
            }

            roomId = selectedRooms["room_id"].ToString();
        }
        private bool CheckDates()
        {
            var startDate = dpNewStartDate.SelectedDate.Value;
            var endDate = dpNewEndDate.SelectedDate.Value;

            if (startDate == null)
            {
                startDate = (DateTime)selectedBook["book_start_date"];
            }

            if(endDate == null)
            {
                endDate = (DateTime)selectedBook["book_end_date"];
            }


            if (startDate > endDate)
            {
                return true;
            }

            return false;
        }
    }
}
