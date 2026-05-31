using System.Linq;
using System.Windows;

namespace yefhf
{
    public partial class MainWindow : Window
    {
        private ssfEntities context = new ssfEntities();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ButtonLogin_Click(object sender, RoutedEventArgs e)
        {
            var user = context.polzovatel.FirstOrDefault(x =>
                x.logins == tbLogin.Text &&
                x.parol == pbPassword.Password);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }

            MessageBox.Show("Добро пожаловать, " + user.user_roles);

            // Здесь позже откроешь окно для менеджера/админа
            GuestWindow window = new GuestWindow();
            window.Show();

            Close();
        }

        private void ButtonGuest_Click(object sender, RoutedEventArgs e)
        {
            GuestWindow window = new GuestWindow();
            window.Show();

            Close();
        }
    }
}