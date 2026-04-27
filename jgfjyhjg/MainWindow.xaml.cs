using jgfjyhjg.Forms;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace jgfjyhjg
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
        }

        private void Page1_Click(object sender, RoutedEventArgs e)
        {
            MyFrame.Content = new Clients();
        }

        private void Page2_Click(object sender, RoutedEventArgs e)
        {
            MyFrame.Content = new Cars();
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            MyFrame.Content = new Orders();
        }

        private void orderdetail_Click(object sender, RoutedEventArgs e)
        {
            MyFrame.Content = new orderdetail();
        }

        private void employee_Click(object sender, RoutedEventArgs e)
        {
            MyFrame.Content = new Employee();
        }

        private void Services_Click(object sender, RoutedEventArgs e)
        {
            MyFrame.Content = new Services();
        }
    }
}
