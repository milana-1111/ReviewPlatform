using ReviewPlatform.Data;
using ReviewPlatform.Models;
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

namespace ReviewPlatform.Windows
{
    /// <summary>
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        AppDbContext db = new AppDbContext();

        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (tbName.Text == "" ||
                tbLogin.Text == "" ||
                pbPassword.Password == "")
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            if (pbPassword.Password != pbPassword2.Password)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }

            bool exists = db.Users.Any(x => x.Login == tbLogin.Text);

            if (exists)
            {
                MessageBox.Show("Пользователь с таким логином уже существует");
                return;
            }

            User user = new User()
            {
                FullName = tbName.Text,
                Login = tbLogin.Text,
                Password = pbPassword.Password,
                RoleId = 2
            };

            db.Users.Add(user);

            db.SaveChanges();

            MessageBox.Show("Регистрация успешно завершена");

            Close();
        }
    }
}
