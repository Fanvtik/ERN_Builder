using ERN_Builder.Model.Sign;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERN_Builder.Interface.Dialog
{
	public interface IAttachDialog
	{
		Task<Sign?> ShowAsync();
	}
}
