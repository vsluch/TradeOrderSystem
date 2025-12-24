using System.Windows;

namespace TradeOrderSystem.Views
{
    public partial class InputDialog : Window
    {
        public string Answer => InputTextBox.Text;

        public InputDialog()
        {
            InitializeComponent();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}