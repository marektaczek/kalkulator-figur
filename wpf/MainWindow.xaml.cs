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

namespace wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void obliczPole(object sender, RoutedEventArgs e)
        {
            var bokKwadratu = int.Parse(bk.Text);

            pk.Text = Math.Pow(bokKwadratu, 2).ToString();

          
        }

        private void obliczObwod(object sender, RoutedEventArgs e)
        {
            var bokKwadratu = int.Parse(bk.Text);

            ok.Text = (4 * bokKwadratu).ToString();
        }

        private void obliczPoleP(object sender, RoutedEventArgs e)
        {
            var bokprostokata1 = int.Parse(bp1.Text);
            var bokprostokata2 = int.Parse(bp2.Text);

            pp.Text = (bokprostokata1*bokprostokata2).ToString();
        }

        private void obliczObwodP(object sender, RoutedEventArgs e)
        {
            var bokprostokata1 = int.Parse(bp1.Text);
            var bokprostokata2 = int.Parse(bp2.Text);
            op.Text = (2*bokprostokata1 + 2*bokprostokata2).ToString();
        }
    }
}