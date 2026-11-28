using CommunityToolkit.Mvvm.ComponentModel;
using ERN_Builder.Model.Graph;
using System.Collections.ObjectModel;

namespace ERN_Builder.DTO.Graph
{
    public partial class GraphDTO : ObservableObject
    {
        [ObservableProperty]
        int id;

        [ObservableProperty]
        string name = "";

        [ObservableProperty]
        private ObservableCollection<Node> nodes = new();

        [ObservableProperty]
        private ObservableCollection<EdgeDTO> edges = new();
    }
}
