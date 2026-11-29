using ERN_Builder.Model.Graph;
using ERN_Builder.Model.Sign;
using ERN_Builder.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERN_Builder.Interface.Repository
{
    public interface ISignRepository : IRepositoryWithImage<Sign> {
		Task UpdateNodeSignsAsync(int nodeId, IEnumerable<int> signIds);
	}

}
