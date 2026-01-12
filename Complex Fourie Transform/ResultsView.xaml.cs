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

namespace Complex_Fourie_Transform
{
    public partial class ResultsView : UserControl
    {
        private readonly SignalModel signalModel;

        public ResultsView(SignalModel model)
        {
            InitializeComponent();
            this.signalModel = model;
        }
    }
}
