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

namespace almawpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        
           
        
            List<string> Fruits = new List<string> { "alma", "körte", "banán", "szilva" };

            public MainWindow()
            {
                InitializeComponent();

                List<string> Colors = new List<string> { "piros", "zöld", "kék" };
                cmb.ItemsSource = Colors;
                lib.ItemsSource = Fruits;

            }

            private void cmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                if (cmb.SelectedItem != null)
                {
                    lb.Content = "kiválasztott szín " + cmb.SelectedItem.ToString();
                }
            }

            private void btnAdd_Click(object sender, RoutedEventArgs e)
            {
                string newItem = tb.Text.Trim();

                if (!string.IsNullOrEmpty(newItem))
                {
                    Fruits.Add(newItem);
                    lib.Items.Refresh();
                    tb.Clear();
                }
                else
                {
                    MessageBox.Show(this, "A mezőt kötelező kitölteni!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }

            private void btnRemove_Click(object sender, RoutedEventArgs e)
            {
                if (lib.SelectedItems.Count == 0)
                {
                    MessageBox.Show(this, "A mezőt kötelező kitölteni!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);

                }
                else
                {
                    var removed = lib.SelectedItems.Cast<string>().ToList();
                    foreach (var part in removed)
                    {
                        Fruits.Remove(part);
                    }
                    lib.Items.Refresh();
                }

            }
        }
    }
    
