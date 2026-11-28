using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERN_Builder.Interface.Navigation
{
    public interface INavigationAware
    {
        Task OnNavigateToAsync(object? param = null);
    }
}
