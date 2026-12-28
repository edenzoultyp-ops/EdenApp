using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace EdenApp.ViewModels
{
    public class AppShellViewModel
    {
        public bool IsAdmin { get; set; } = true;
        public ICommand LogoutCommand { get; }
        public AppShellViewModel()
        {
        }
    }
}
