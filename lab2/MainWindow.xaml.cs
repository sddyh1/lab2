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

namespace lab2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
            int ind = 0;
        
        public MainWindow()
        {
            InitializeComponent();
        }
        private void MenueItem(object sender, RoutedEventArgs e)
        {
            if (ind == 0)
            {
                Back.Background = Brushes.LightGreen;
                ++ind;
            }
            else if (ind == 1)
            {
                Back.Background = Brushes.Red;
                ++ind;
            }
            else
            {
                Back.Background = Brushes.Yellow;
                ind = 0;
            }

        }
        private void Info(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("zxcz");
        }

        private void Element_MouseEnter(object sender, MouseEventArgs e)
        {
            FrameworkElement? fe = sender as FrameworkElement;
            if (fe != null && fe.Tag != null)
            switch (fe.Tag.ToString())
            {
                case "1":
                    status.Text = "меняет фон";
                    break;
                case "2":
                        status.Text = "инфо";
                        break;
                case "3":
                        status.Text = "меняет фон";
                        break;
                case "4":
                        status.Text = "инфо";
                        break;
                case "5":
                        status.Text = "выход";
                        break;
                }


            else
            {
                status.Text = string.Empty;
            }
        }
        private void Exit(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void MenuItemRed_Click(object sender, RoutedEventArgs e)
        {
            MainInk.DefaultDrawingAttributes.Color = Colors.Red;
        }
        private void MenuItemBlue_Click(object sender, RoutedEventArgs e)
        {
            MainInk.DefaultDrawingAttributes.Color = Colors.Blue;
        }
        private void MenuItemGreen_Click(object sender, RoutedEventArgs e)
        {
            MainInk.DefaultDrawingAttributes.Color = Colors.Green;
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            
           MainInk.DefaultDrawingAttributes.Width = e.NewValue;
           MainInk.DefaultDrawingAttributes.Height = e.NewValue;
        }
        private void MenuItemDraw(object sender, RoutedEventArgs e)
        {
            MainInk.DefaultDrawingAttributes.Color = Colors.Green;
        }
        private void MenuItemRedact(object sender, RoutedEventArgs e)
        {
            MainInk.DefaultDrawingAttributes.Color = Colors.White;
        }
        private void MenuItemDelete(object sender, RoutedEventArgs e)
        {
            this.MainInk.Strokes.Clear();
        }
    }
}