using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.ViewModels
{
    public class ComboBoxItem<T>
    {
        public ComboBoxItem(string name, T value)
        {
            Name = name;
            Value = value;
        }

        public string Name { get;private set; }
        public T Value { get; private set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
