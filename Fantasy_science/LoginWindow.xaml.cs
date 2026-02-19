using Microsoft.EntityFrameworkCore;
using Fantasy_science.Models;
using System.Linq;
using System.Windows;

namespace Fantasy_science
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new FantasyScienceContext())
            {
                var worker = db.Workers
                    .Include(w => w.IdPostNavigation) 
                    .FirstOrDefault(u => u.Login == TxtLogin.Text && u.Password == TxtPassword.Password);

                if (worker != null)
                {
                    string roleName = worker.IdPostNavigation.PostName;
                    MainWindow mainWindow = new MainWindow(
                        roleName,
                        worker.IdOffice,
                        $"{worker.Surname} {worker.Name} {worker.Patronymic}"
                    );
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль");
                }
            }
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow("гость", 0, "Гость");
            mainWindow.Show();
            this.Close();
        }
    }
}
