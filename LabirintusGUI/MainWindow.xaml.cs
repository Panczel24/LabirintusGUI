using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.IO;
using System.Windows.Shapes;

namespace LabirintusGUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            for (int i = 5; i <= 20; i++)
            {
                cbSorokSzama.Items.Add(i);
                cbOszlopokSzama.Items.Add(i);
            }

            for (int i = 1; i <= 16; i++)
            {
                cbAllomanyIndexe.Items.Add(i);
            }
            cbSorokSzama.SelectedIndex = 12;
            cbOszlopokSzama.SelectedIndex = 12;
            cbAllomanyIndexe.SelectedIndex = 3;

        }

        private void btnLetrehoz_Click(object sender, RoutedEventArgs e)
        {
            for (int i = 0; i< MyLab.Children.Count;)
            {
                if (MyLab.Children[i] is CheckBox)
                {
                    MyLab.Children.Remove(MyLab.Children[i] as CheckBox);
                }
                else
                {
                    i++;
                }
            }
            int sorokSzama = (int)cbSorokSzama.SelectedItem;
            int oszlopokSzama = (int)cbOszlopokSzama.SelectedItem;
            for(int r = 0; r < sorokSzama; r++)
            {
                for (int c = 0; c < oszlopokSzama; c++)
                {
                    CheckBox aktualis = new CheckBox();
                    aktualis.Margin = new Thickness(20 + c*15, 90 + r*15, 0, 0);
                    if(r== 0 || r == sorokSzama-1 || c == 0 || c == oszlopokSzama-1)
                    {
                        aktualis.IsChecked = true;
                        aktualis.IsEnabled = false;
                    }
                    if(r ==1 && c == 0 || c==oszlopokSzama-1 && r== sorokSzama-2 )
                    {
                        aktualis.IsChecked = false;
                    }



                    MyLab.Children.Add(aktualis);
                }
            }
        }

        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            List<string> ki = new List<string>();
            int sorokszama = (int)cbSorokSzama.SelectedItem;
            int oszlopokszama = (int)cbOszlopokSzama.SelectedItem;
            string sor = "";
            int sz = 0;
            int allomanyIndexe = (int)cbAllomanyIndexe.SelectedItem;
            foreach (var item in MyLab.Children)
            {
                if (item is CheckBox)
                {
                    CheckBox aktualis = item as CheckBox;
                    sor += (bool)aktualis.IsChecked ? "x" : " ";
                    sz++;
                }
                if(sz == oszlopokszama)
                {
                    ki.Add(sor);
                    sz = 0;
                    sor = "";
                }
            }
            try
            {
                File.WriteAllLines($"Lab{allomanyIndexe}.txt", ki);
                MessageBox.Show("Sikeres mentés!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}