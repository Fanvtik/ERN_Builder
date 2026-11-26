using ERN_Builder.Model.Sign;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERN_Builder.DTO.Graph
{
	internal class NodeDTO
	{
		public int Id { get; set; }
		public string Label { get; set; } = "";

		public string Address { get; set; } = "";
		public List<Model.Sign.Sign> Signs { get; set; } = new();
	}
}
