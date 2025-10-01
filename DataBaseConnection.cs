using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Controls;
using System.Xml.Linq;

namespace Reserva_Hoteles
{
    internal class DataBaseConnection
    {
        static public DataTable clientsData;
        static public DataTable roomsData;
        static public DataTable booksData;

        static string connectionString = "Server=localhost\\SQLEXPRESS;Database=Hotel;Trusted_Connection=True;TrustServerCertificate=True;";
        static public void LoadClientData(DataGrid dataGridClients)
        {
            if(dataGridClients == null)
            {
                return;
            }
            string query = "select * from clients";
            clientsData = GetDataTableQuery(query);
            dataGridClients.ItemsSource = clientsData.DefaultView;
        }

        static public void LoadRoomData(DataGrid dataGridRooms)
        {

            string query = "select r.room_id, b.bed_name, c.cat_name , r.room_floor, r.room_number, r.room_price, r.room_isAvaible From rooms as r inner join beds as b on r.room_bed = b.bed_id inner join categories as c on r.room_cat = c.cat_id";
            roomsData = GetDataTableQuery(query);
            dataGridRooms.ItemsSource = roomsData.DefaultView; 
        }

        static public void LoadBookingData(DataGrid dataGridBookings)
        {
            string query = "select b.book_id, c.client_name, r.room_id, r.room_number, datediff(day,b.book_start_date,b.book_end_date) as book_length, (datediff(day,b.book_start_date,b.book_end_date) * b.book_people * r.room_price) as price, r.room_isAvaible,b.book_start_date,b.book_end_date from bookings as b inner join clients as c on b.book_client = c.client_id inner join rooms as r on b.book_room = r.room_id";
            booksData = GetDataTableQuery(query);
            dataGridBookings.ItemsSource = booksData.DefaultView;
        }

        static private DataTable GetDataTableQuery(string query)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlDataAdapter dataAdapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable dataTable = new DataTable();
                        dataAdapter.Fill(dataTable);

                        return dataTable;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                    return null;
                }
            }
        }

        static public bool InsertClient(string name, string surname, string email)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "insert into clients (client_name,client_surname,client_email) values (@value1, @value2, @value3)";

                    using(SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@value1", name);
                        command.Parameters.AddWithValue("@value2", surname);
                        command.Parameters.AddWithValue("@value3", email);

                        if (command.ExecuteNonQuery() > 0)
                        {
                            return true;
                        }
                        return false;
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                    return false;
                }
            }
        }

        static public bool InsertBooking(string clientId, string roomId, string bookPeople, DateTime startDate, DateTime endDate)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "insert into bookings (book_client, book_room, book_people, book_start_date, book_end_date) values (@value1, @value2, @value3, @value4, @value5)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@value1", clientId);
                        command.Parameters.AddWithValue("@value2", roomId);
                        command.Parameters.AddWithValue("@value3", bookPeople);
                        command.Parameters.AddWithValue("@value4", startDate);
                        command.Parameters.AddWithValue("@value5", endDate);


                        if (command.ExecuteNonQuery() > 0)
                        {
                            return true;
                        }
                        return false;
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                    return false;
                }
            }
        }
        static public bool DeleteClient(string clientId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "delete from clients where client_id = @clientId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@clientId", clientId);

                        if (command.ExecuteNonQuery() > 0)
                        {
                            return true;
                        }
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                    return false;
                }
            }
        }
        public static void RoomAvaibleUpdate(string roomId, string NewStatus)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "update rooms set room_isAvaible = @status where room_id = @AffectedRoom";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@status", NewStatus);
                        command.Parameters.AddWithValue("@AffectedRoom", roomId);

                        if (command.ExecuteNonQuery() > 0)
                        {
                            return;
                        }
                        return;
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                    return;
                }
            }
        }

        public static bool UpdateBooking(string bookId, Dictionary<string,object> newData)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    List<string> columns = new List<string>();
                    List<SqlParameter> parameters = new List<SqlParameter>();


                    foreach (var item in newData)
                    {
                        string paramName = "@" + item.Key;
                        columns.Add($"{item.Key} = {paramName}");
                        parameters.Add(new SqlParameter(paramName, item.Value ?? DBNull.Value));
                    }
                    string query = $"update bookings set {string.Join(", ", columns)} where book_id = @bookId";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddRange(parameters.ToArray());
                        command.Parameters.AddWithValue("@bookId", bookId);

                        if (command.ExecuteNonQuery() > 0)
                        {
                            return true;
                        }
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                    return false;
                }
            }
        }
        static public bool CheckClient(string name, string surname)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "select count(*) from clients where client_name = @ClientName and client_surname = @ClientSurnmae";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ClientName", name);
                        command.Parameters.AddWithValue("@ClientSurname", surname);
                        return (int)command.ExecuteScalar() > 0;
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                    return false;
                }
            }
        }
        static public bool CheckClient(string id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "select count(*) from clients where client_id = @Client_id";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Client_id", id);
                        return (int)command.ExecuteScalar() > 0;
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                    return false;
                }
            }
        }

        static public bool CheckRoom(string id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "select count(*) from rooms where room_id = @room_id";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@room_id", id);
                        return (int)command.ExecuteScalar() > 0;
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                    return false;
                }
            }
        }
    }
}
