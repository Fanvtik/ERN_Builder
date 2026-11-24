using Microsoft.Msagl.Drawing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERN_Builder.Service.Graph
{
	public static class GraphStyler
	{
		public static void SetDefaultNodeStyle(Node node)
		{
			node.Attr.Shape = Shape.Circle;
			node.Attr.FillColor = Color.LightBlue;
			node.Attr.LineWidth = 2;
		}
		public static void SetDefaultEdgeStyle(Edge edge)
		{

			edge.Attr.LineWidth = 2;
			edge.Attr.ArrowheadAtTarget = ArrowStyle.Normal;
		}
	}
}
