using System.Windows;
using TradeOrderSystem.ViewModels;

namespace TradeOrderSystem.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}