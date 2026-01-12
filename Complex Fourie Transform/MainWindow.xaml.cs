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
        private readonly SignalModel signalModel;

        public MainWindow()
        {
            InitializeComponent();

            signalModel = new SignalModel();

            NavList.SelectedIndex = 0;
        }

        private void NavList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (NavList.SelectedItem is not ListBoxItem item)
                return;

            switch (item.Content.ToString())
            {
                case "Setup":
                    MainContent.Content = new SetupView(signalModel);
                    break;

                case "Calculation":
                    MainContent.Content = new CalculationView(signalModel);
                    break;

                case "Results":
                    MainContent.Content = new ResultsView(signalModel);
                    break;
            }
        }
    }
}
