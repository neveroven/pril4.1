using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MySql.Data;
using MySql.Data.MySqlClient;

namespace pril4._1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string connectionString = "server=localhost;uid=root;pwd=root;database=pr4.1;";
        private string login;
        private string password;
        private bool check = false;
        private int checkAttempt = 0;

        public MainWindow()
        {
            InitializeComponent();
            int i = new Random(3).Next();
            ib1.Angle += 90;
            ib2.Angle += 90;
            ib3.Angle += 90;
            ib4.Angle += 90;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            login = LTB.Text;
            password = PTB.Text;
            if (!(login == null || password == null || login == "" || password == ""))
            {

                var conn = new MySqlConnection(connectionString);
                conn.Open();
                string sql = $"Select UserStatus, Blocked FROM Users WHERE Login = \"{login}\" and Password = \"{password}\"";
                var command = new MySqlCommand(sql, conn);
                var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    bool UserStatus = reader.GetBoolean(0);
                    bool Blocked = reader.GetBoolean(1);
                    if (Blocked)
                    {
                        MessageBox.Show("Ваш аккаунт заблокирован, обратитесь к адиминистратору");
                        return;
                    }
                    if (!check)
                    {
                        checkAttempt++;
                        MessageBox.Show("Капча не пройдена");
                        if (checkAttempt == 3)
                        {
                            MessageBox.Show("Капча не пройдена 3 раза вы заблокированы, обратитесь к администратору");
                            reader.Close();

                            command = new MySqlCommand($"Update Users Set Blocked = true WHERE login = \"{login}\"", conn);
                            command.ExecuteNonQuery();
                        }
                        return;
                    }
                    MessageBox.Show("Вы успешно авторизовались");
                    Window1 v = new Window1(UserStatus);
                    conn.Close();
                    v.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Логин или пароль не верны");
                }
            }
            else {
                MessageBox.Show("Поля логин или пароль не заполнены");
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            ib1.Angle += 90;
            ib2.Angle += 90;
            ib3.Angle += 90;
            ib4.Angle += 90;
            if (ib1.Angle == 450)
            {
                ib1.Angle = 90;
            }
            if (ib1.Angle == 360|| ib1.Angle == 0)
            {
                check = true;
            }
            else
            {
                check = false;
            }
        }
    }
}