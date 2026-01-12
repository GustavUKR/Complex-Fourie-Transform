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

namespace Complex_Fourie_Transform
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            NavList.SelectedIndex = 0; // Default to Setup
        }

        private void NavList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (NavList.SelectedItem is not ListBoxItem item)
                return;

            switch (item.Content.ToString())
            {
                case "Setup":
                    MainContent.Content = CreateView("Setup View");
                    break;

                case "Calculation":
                    MainContent.Content = CreateView("Calculation View");
                    break;

                case "Results":
                    MainContent.Content = CreateView("Results View");
                    break;
            }
        }

        private UIElement CreateView(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = 28,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };
        }
    }
}