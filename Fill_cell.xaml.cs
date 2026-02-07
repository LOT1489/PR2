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
using System.Data.Common;

namespace SKLAD
{
    public partial class Fill_cell : Window
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Konan\Desktop\Praktika\Files\is_sklad\склад.accdb";
        public Fill_cell()
        {
            InitializeComponent();
            LoadCargoData();
            LoadCellData();
            LoadMovements();
        }

        private void exit(object sender, RoutedEventArgs e)
        {
            var autW = new cell_logist();
            autW.Show();
            Close();
        }

        private void LoadCargoData()
        {
            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                string query = "SELECT Наименование FROM Груз";
                OleDbCommand command = new OleDbCommand(query, connection);
                connection.Open();

                OleDbDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    string cargoName = reader["Наименование"].ToString();
                    addgr.Items.Add(reader["Наименование"].ToString());
                }
            }
        }


        private void LoadCellData()
        {
            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                string query = "SELECT [Имя/номер] FROM Ячейка WHERE Статус = 'Пусто'";
                OleDbCommand command = new OleDbCommand(query, connection);
                connection.Open();

                OleDbDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    string cellName = reader["Имя/номер"].ToString();
                    addya.Items.Add(reader["Имя/номер"].ToString());
                }
            }
        }


        private void AddMovementButton_Click(object sender, RoutedEventArgs e)
        {
            string selectedCargo = addgr.SelectedItem?.ToString();
            string selectedCell = addya.SelectedItem?.ToString();
            string currentUserLogin = UserSession.CurrentUserLogin;

            if (string.IsNullOrEmpty(selectedCargo) || string.IsNullOrEmpty(selectedCell))
            {
                MessageBox.Show("Выберите груз и ячейку.");
                return;
            }

            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                connection.Open();
                OleDbTransaction transaction = connection.BeginTransaction();

                try
                {

                    string insertMovementQuery = @"
                    INSERT INTO Перемещение ([Сотрудник], [Груз], [Ячейка])
                    VALUES (@Employee, @Cargo, @Cell)";
                    OleDbCommand command = new OleDbCommand(insertMovementQuery, connection, transaction);
                    command.Parameters.AddWithValue("@Employee", currentUserLogin);
                    command.Parameters.AddWithValue("@Cargo", selectedCargo);
                    command.Parameters.AddWithValue("@Cell", selectedCell);
                    command.ExecuteNonQuery();

                    string updateCellQuery = "UPDATE Ячейка SET Статус = 'Занято', Груз = @Cargo WHERE [Имя/номер] = @Cell";
                    OleDbCommand updateCellCommand = new OleDbCommand(updateCellQuery, connection, transaction);
                    updateCellCommand.Parameters.AddWithValue("@Cargo", selectedCargo);
                    updateCellCommand.Parameters.AddWithValue("@Cell", selectedCell);
                    updateCellCommand.ExecuteNonQuery();

                    string updateCargoQuery = "UPDATE Груз SET Ячейка = @Cell WHERE Наименование = @Cargo";
                    OleDbCommand updateCargoCommand = new OleDbCommand(updateCargoQuery, connection, transaction);
                    updateCargoCommand.Parameters.AddWithValue("@Cell", selectedCell);
                    updateCargoCommand.Parameters.AddWithValue("@Cargo", selectedCargo);
                    updateCargoCommand.ExecuteNonQuery();

                    transaction.Commit();
                    MessageBox.Show("Перемещение успешно добавлено!");


                    addya.Items.Clear();
                    LoadCellData();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private void LoadMovements()
        {
            deleteComboBox.Items.Clear();

            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                string query = "SELECT [Груз], [Ячейка] FROM Перемещение";
                OleDbCommand command = new OleDbCommand(query, connection);
                connection.Open();

                OleDbDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    string cargo = reader["Груз"].ToString();
                    string cell = reader["Ячейка"].ToString();
                    deleteComboBox.Items.Add($"{cargo} - {cell}");
                }
            }
        }

        private void DeleteMovementButton_Click(object sender, RoutedEventArgs e)
        {
            if (deleteComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись для удаления.");
                return;
            }

            string selectedMovement = deleteComboBox.SelectedItem.ToString();
            string[] parts = selectedMovement.Split(new string[] { " - " }, StringSplitOptions.None);
            string selectedCargo = parts[0];
            string selectedCell = parts[1];

            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                connection.Open();
                OleDbTransaction transaction = connection.BeginTransaction();

                try
                {
                    string deleteMovementQuery = "DELETE FROM Перемещение WHERE [Груз] = @Cargo AND [Ячейка] = @Cell";
                    OleDbCommand deleteCommand = new OleDbCommand(deleteMovementQuery, connection, transaction);
                    deleteCommand.Parameters.AddWithValue("@Cargo", selectedCargo);
                    deleteCommand.Parameters.AddWithValue("@Cell", selectedCell);
                    deleteCommand.ExecuteNonQuery();

                    string updateCellQuery = "UPDATE Ячейка SET Груз = NULL, Статус = 'Пусто' WHERE [Имя/номер] = @Cell";
                    OleDbCommand updateCellCommand = new OleDbCommand(updateCellQuery, connection, transaction);
                    updateCellCommand.Parameters.AddWithValue("@Cell", selectedCell);
                    updateCellCommand.ExecuteNonQuery();

                    string updateCargoQuery = "UPDATE Груз SET Ячейка = NULL WHERE Наименование = @Cargo";
                    OleDbCommand updateCargoCommand = new OleDbCommand(updateCargoQuery, connection, transaction);
                    updateCargoCommand.Parameters.AddWithValue("@Cargo", selectedCargo);
                    updateCargoCommand.ExecuteNonQuery();

                    transaction.Commit();
                    MessageBox.Show("Запись успешно удалена!");

                    LoadMovements();
                    addya.Items.Clear();
                    LoadCellData();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }

        }
    }
}