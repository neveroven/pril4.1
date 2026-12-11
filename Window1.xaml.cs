using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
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

namespace pril4._1
{

    public partial class Window1 : Window
    {
        public bool isadmin;
        public string connstring = "server=localhost;uid=root;pwd=root;database=pr4.1;";

        private MySqlDataAdapter _adapter;
        private DataTable _table;
        private MySqlConnection _connection;
        public Window1(bool admin)
        {
            InitializeComponent();
            isadmin = admin;
            loadUser();
        }
        public void loadUser()
        {
            if (isadmin)
            {
                buttonTable.Visibility = Visibility.Visible;
                insertBut.Visibility = Visibility.Visible;
                saveBut.Visibility = Visibility.Visible;
            }

            string sql = "SELECT * FROM users WHERE UserStatus = false";

            _connection = new MySqlConnection(connstring);
            _connection.Open();

            _adapter = new MySqlDataAdapter(sql, _connection);

            var builder = new MySqlCommandBuilder(_adapter);

            _table = new DataTable();
            _adapter.Fill(_table);

            usersgrid.ItemsSource = _table.DefaultView;

        }


        private void buttonTable_Click(object sender, RoutedEventArgs e)
        {
            usersgrid.Visibility = Visibility.Visible;
        }

        private void insertBut_Click(object sender, RoutedEventArgs e)
        {
            if (_table == null)
            {
                MessageBox.Show("Таблица не загружена.");
                return;
            }

            _table.Rows.Add(_table.NewRow());

            usersgrid.ScrollIntoView(usersgrid.Items[usersgrid.Items.Count - 1]);

        }

        private void saveBut_Click(object sender, RoutedEventArgs e)
        {
            usersgrid.CommitEdit(DataGridEditingUnit.Cell, true);
            usersgrid.CommitEdit(DataGridEditingUnit.Row, true);

            try
            {
                int changed = _adapter.Update(_table);
                MessageBox.Show($"Сохранено строк: {changed}");
                loadUser(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }
    }
}