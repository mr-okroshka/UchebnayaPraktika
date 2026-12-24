using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Bookstore.ViewModels
{
    public delegate Page PageOpenDelegate();
    public class PageView
    {
        public PageView(string pageName)
        {
            PageName = pageName;
        }

        public string PageName {  get; private set; }
        public event PageOpenDelegate? PageCreation;

        public void Selected()
        {
            if(PageCreation != null) 
                MainWindow.Window?.OpenPage(PageCreation.Invoke());
            
        }
    }
}
