using System.Linq;
using System.Windows;

namespace yefhf
{
    public partial class GuestWindow : Window
    {
        private ssfEntities context = new ssfEntities();

        public GuestWindow()
        {
            InitializeComponent();

            dgProducts.ItemsSource = context.vseostalnoe.ToList();
        }
    }
}