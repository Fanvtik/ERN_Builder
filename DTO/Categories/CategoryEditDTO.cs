using CommunityToolkit.Mvvm.ComponentModel;

namespace ERN_Builder.DTO.Sign
{
    public partial class CategoryEditDTO : ObservableObject
    {
        [ObservableProperty]
        private string number = "";

        [ObservableProperty]
        private string name = "";

        [ObservableProperty]
        private string description = "";

        [ObservableProperty]
        private string? numberError;

        [ObservableProperty]
        private string? nameError;

        [ObservableProperty]
        private string? formError;
    }
}
