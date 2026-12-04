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
            if (int.TryParse(bk.Text, out int bokKwadratu))
            {
                pk.Text = Math.Pow(bokKwadratu, 2).ToString();
            }
            else
            {
                MessageBox.Show("Długośc boku musi być liczbą", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

        }

        private void obliczObwod(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(bk.Text, out int bokKwadratu))
            {
                ok.Text = (bokKwadratu * 4).ToString();
            }
            else
            {
                MessageBox.Show("Długośc boku musi być liczbą", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void obliczPoleP(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(bp1.Text, out int bokProstokata1) && int.TryParse(bp2.Text, out int bokProstokata2))
            {
                pp.Text = (bokProstokata1 * bokProstokata2).ToString();
            }
            else
            {
                MessageBox.Show("Długośc boku musi być liczbą", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            
        }

        private void obliczObwodP(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(bp1.Text, out int bokProstokata1) && int.TryParse(bp2.Text, out int bokProstokata2))
            {
                op.Text = (bokProstokata1 * 2 + bokProstokata2 * 2).ToString();
            }
            else
            {
                MessageBox.Show("Długośc boku musi być liczbą", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private double Heron(int a, int b, int c)
        {
            double p = (a + b + c) / 2.0;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }

        private void obliczWysokoscT(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(bt1.Text, out int a) && int.TryParse(bt2.Text, out int b) && int.TryParse(bt3.Text, out int c) && a > 0 && b > 0 && c > 0)
            {
                if (a + b <= c || a + c <= b || b + c <= a)
                {
                    MessageBox.Show("Z podanych odcinków nie można zbudować trójkąta.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    double pole = Heron(a, b, c);
                    double wysokosc = (2.0 * pole) / a;
                    wt.Text = wysokosc.ToString("0.##");
                }
            }
            else
            {
                MessageBox.Show("Długość boku musi być dodatnią liczbą.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void obliczPoleT(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(bt1.Text, out int a) && int.TryParse(bt2.Text, out int b) && int.TryParse(bt3.Text, out int c) && a > 0 && b > 0 && c > 0)
            {
                if (a + b <= c || a + c <= b || b + c <= a)
                {
                    MessageBox.Show("Z podanych odcinków nie można zbudować trójkąta.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    double pole = Heron(a, b, c);
                    pt.Text = pole.ToString("0.##");
                }

            }
            else
            {
                MessageBox.Show("Długość boku musi być dodatnią liczbą.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void obliczObwodT(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(bt1.Text, out int a) && int.TryParse(bt2.Text, out int b) && int.TryParse(bt3.Text, out int c) && a > 0 && b > 0 && c > 0)
            {
                if (a + b <= c || a + c <= b || b + c <= a)
                {
                    MessageBox.Show("Z podanych odcinków nie można zbudować trójkąta.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    int obwod = a + b + c;
                    ot.Text = obwod.ToString();
                }
            }
            else
            {
                MessageBox.Show("Długość boku musi być dodatnią liczbą.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void obliczPoleO(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(ro.Text, out double promien) && promien > 0)
            {
                double pole = Math.PI * Math.Pow(promien, 2);
                po.Text = pole.ToString("0.##");
            }
            else
            {
                MessageBox.Show("Długość promienia musi być dodatnia.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void obliczObwodO(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(ro.Text, out double promien) && promien > 0)
            {
                double obw = 2 * Math.PI * promien;
                oo.Text = obw.ToString("0.##");
            }
            else
            {
                MessageBox.Show("Długość promienia musi być dodatnia.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}