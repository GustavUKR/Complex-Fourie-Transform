using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Complex_Fourie_Transform
{
    public class SignalModel
    {
        public ObservableCollection<SignalComponent> Components { get; }
            = new ObservableCollection<SignalComponent>();
    }
}
