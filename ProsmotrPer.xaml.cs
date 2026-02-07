using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Data;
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

    public partial class ProsmotrPer : Window
    {
        public ProsmotrPer()
        {
            InitializeComponent();
            LoadCellsData();
        }

        private void exit_click(object sender, RoutedEventArgs e)
        {
            var autW = new adminS();
            autW.Show();
            Close();
        }

        private void LoadCellsData()
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\Users\\Konan\\Desktop\\Praktika\\Files\\is_sklad\\склад.accdb;"))
                {
                    connection.Open();
                    string query = "SELECT * FROM Перемещение";
                    using (OleDbDataAdapter adapter = new OleDbDataAdapter(query, connection))
                    {
                        DataTable cellsTable = new DataTable();
                        adapter.Fill(cellsTable);
                        dataper.ItemsSource = cellsTable.DefaultView;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

    }
}
