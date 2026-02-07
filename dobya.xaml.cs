using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Data.OleDb;

namespace SKLAD
{
    public partial class dobya : Window
    {
        public dobya()
        {
            InitializeComponent();
        }

        private void exit_Click(object sender, RoutedEventArgs e)
        {
            var adm = new adminS();
            adm.Show();
            Close();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string cellName = number.Text.Trim();

            if (!string.IsNullOrEmpty(cellName))
            {
                try
                {
                    using (OleDbConnection connection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\Users\\Konan\\Desktop\\Praktika\\Files\\is_sklad\\склад.accdb;"))
                    {
                        connection.Open();
                        string query = "INSERT INTO Ячейка ([Имя/номер], Статус) VALUES (@name, @status)";
                        using (OleDbCommand command = new OleDbCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@name", cellName);
                            command.Parameters.AddWithValue("@status", "Пусто");
                            command.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Ячейка успешно добавлена!");
                    number.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Введите имя/номер ячейки.");
            }
        }
    }
}
