using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Connectiontest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SqlConnection connection; // вынести в класс form??

            string connectionString = "Server=(localdb)\\mssqllocaldb;Database=library;Trusted_Connection=True;";

            connection = new SqlConnection(connectionString);
            SqlDataReader reader = null;

            SqlCommand command = new SqlCommand("SELECT * FROM [book]", connection);
            connection.Open();
            reader = command.ExecuteReader();
            string[] tempstring = new string[5];//По колличеству столбцов
            while (reader.Read())
            {
                tempstring[0] = (Convert.ToString(reader["ID книги"]));
                tempstring[1] = (Convert.ToString(reader["название"]));
                tempstring[2] = (Convert.ToString(reader["год публикации"]));
                tempstring[3] = (Convert.ToString(reader["автор ID"]));
                tempstring[4] = (Convert.ToString(reader["жанр ID"]));
                Console.WriteLine(tempstring[0].ToString(), tempstring[1].ToString(), tempstring[2].ToString(), tempstring[3].ToString(), tempstring[4]);
            }
                reader.Close();
            connection.Close();
        }
    }
}
