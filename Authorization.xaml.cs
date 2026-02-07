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
using System.Windows.Threading;
using System.IO;
using System.Security.Cryptography;
using System.Data.SqlClient;

namespace SKLAD
{
    public static class UserSession
    {
        public static string CurrentUserLogin { get; set; }
        public static string CurrentUserRole { get; set; }
    }
    public partial class Authorization : Window
    {
        private int loginAttempts = 0;
        private const int MaxLoginAttempts = 3;
        private const int LockoutTimeInSeconds = 10;
        private DispatcherTimer lockoutTimer;

        

        public Authorization()
        {
            InitializeComponent();
            InitializeLockoutTimer();
        }
        private void InitializeLockoutTimer()
        {
            lockoutTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(LockoutTimeInSeconds)
            };
            lockoutTimer.Tick += UnlockLogin;
        }
        private void authorization_click(object sender, RoutedEventArgs e)
        {
            if (lockoutTimer.IsEnabled)
            {
                ShowError($"Попробуйте снова через {LockoutTimeInSeconds} секунд.");
                return;
            }

            string login = Login.Text;
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Пожалуйста, заполните все поля.");
                return;
            }

            string check = CheckPass(login, password);

            if (login == "Admin" && password == "Admin")
            {
                var admin = new registration();
                admin.Show();
                Close();
            }
         
            if (check != "false")
            {
                UserSession.CurrentUserLogin = login;
                UserSession.CurrentUserRole = check;

                if (check == "администратор") // Proverka1!
                {
                    var admW = new adminS();
                    admW.Show();
                    Close();
                }
                else if (check == "логист") // Proverka2!
                {
                    var logW = new logist();
                    logW.Show();
                    Close();
                }
                
            }
            else
            {
                loginAttempts++;
                if (loginAttempts >= MaxLoginAttempts)
                {

                    ShowError($"Аккаунт заблокирован на {LockoutTimeInSeconds} секунд.");
                    if (!lockoutTimer.IsEnabled)
                    {
                        lockoutTimer.Start();
                    }

                }
                else
                {
                    ShowError($"Неверные логин или пароль. Осталось попыток: {MaxLoginAttempts - loginAttempts}");
                }
            }
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }

        private string CheckPass(string login, string password)
        {
            string connectionString = @"Data Source=localhost;Initial Catalog=Sklad;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Пароль, Должность FROM Сотрудники WHERE Логин = @login";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@login", login);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string savedHashedPassword = reader["Пароль"].ToString();
                            string role = reader["Должность"].ToString();

                            string salt = "";
                            string hashedPassword = HashPassword(password, salt);

                            if (hashedPassword == savedHashedPassword)
                            {
                                return role.Trim().ToLower();
                            }
                        }
                    }
                }
            }

            return "false";
        }

        private string HashPassword(string password, string salt)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] saltedPassword = Encoding.UTF8.GetBytes(password + salt);
                byte[] hashBytes = sha256.ComputeHash(saltedPassword);
                return Convert.ToBase64String(hashBytes);
            }
        }

        private void UnlockLogin(object sender, EventArgs e)
        {
            lockoutTimer.Stop();
            loginAttempts = 0;
            ShowError("Вы можете попытаться войти снова.");
        }
        private void back_click(object sender, RoutedEventArgs e)
        {
            var mainW = new MainWindow();
            mainW.Show();
            Close();
        }
    }
}
