using CommunityToolkit.Mvvm.ComponentModel;

namespace ERN_Builder.DTO.Graph
{
    public partial class EdgeDTO : ObservableObject
    {
        [ObservableProperty]
        private int id;

        [ObservableProperty]
        private string source = "";

        [ObservableProperty]
        private string target = "";

        [ObservableProperty]
        private double weight = 1;

        [ObservableProperty]
        private int graphId;
    }
}