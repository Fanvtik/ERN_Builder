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
            node.Attr.LabelMargin = 8;
            node.Attr.Shape = Shape.Box;
            node.Attr.XRadius = 8;
            node.Attr.YRadius = 8;
            node.Attr.FillColor = new Color(219, 234, 254); // світло-блакитний (#DBEAFE)
            node.Attr.Color = new Color(37, 99, 235);       // синя рамка (#2563EB)
            node.Attr.LineWidth = 1.5;
            node.Attr.Padding = 6;

            if (node.Label != null)
            {
                node.Label.FontSize = 10;
                node.Label.FontName = "Segoe UI";
                node.Label.FontColor = new Color(15, 23, 42);
            }
        }

        public static void SetDefaultEdgeStyle(Edge edge)
		{

			edge.Attr.LineWidth = 2;
			edge.Attr.ArrowheadAtTarget = ArrowStyle.Normal;
		}
	}
}
