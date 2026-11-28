using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERN_Builder.DTO.Graph
{
	public class PathResult
	{
		public List<string> Path { get; set; } = new();

		public double? TotalWeight { get; set; }
	}
}
