using System;
using System.Collections.Generic;
using System.Data.OleDb;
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

namespace SKLAD
{
    public partial class Priemgruza : Window
    {
        public Priemgruza()
        {
            InitializeComponent();
            LoadGruzNames();
        }

        private void LoadGruzNames()
        {
            try
            {
                string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Konan\Desktop\Praktika\Files\is_sklad\склад.accdb";
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT Наименование FROM Груз";
                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        using (OleDbDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                GruzComboBox.Items.Add(reader["Наименование"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке наименований грузов: " + ex.Message);
            }
        }

        private void exit(object sender, RoutedEventArgs e)
        {
            var autW = new Gruz();
            autW.Show();
            Close();
        }

        private void AddCGruz_Click(object sender, RoutedEventArgs e)
        {
            string name = Name.Text;
            if (int.TryParse(Weight.Text, out int weight) &&
                int.TryParse(this.kolvo.Text, out int kolvo))
            {
                try
                {
                    string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Konan\Desktop\Praktika\Files\is_sklad\склад.accdb";
                    using (OleDbConnection connection = new OleDbConnection(connectionString))
                    {
                        connection.Open();
                        string query = "INSERT INTO Груз ([Наименование], [Масса], [Кол-во]) VALUES (?, ?, ?)";
                        using (OleDbCommand command = new OleDbCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("?", name);
                            command.Parameters.AddWithValue("?", weight);
                            command.Parameters.AddWithValue("?", kolvo);

                            command.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Груз успешно добавлен.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при добавлении груза: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Введите корректные значения для массы и количества.");
            }
        }

        private void DeleteGruz_Click(object sender, RoutedEventArgs e)
        {
            string selectedGruz = GruzComboBox.SelectedItem as string;

            if (string.IsNullOrEmpty(selectedGruz))
            {
                MessageBox.Show("Пожалуйста, выберите груз для удаления.");
                return;
            }

            try
            {
                string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Konan\Desktop\Praktika\Files\is_sklad\склад.accdb";
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM Груз WHERE Наименование = ?";
                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("?", selectedGruz);
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Груз успешно удален.");
                            GruzComboBox.Items.Remove(selectedGruz);
                        }
                        else
                        {
                            MessageBox.Show("Груз не найден.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении груза: " + ex.Message);
            }
        }

    }
}
