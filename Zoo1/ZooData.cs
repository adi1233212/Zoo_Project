using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo1
{
    public static class ZooData
    {
        public static ObservableCollection<Animal> Animals { get; set; } = new ObservableCollection<Animal>();
    }

}
