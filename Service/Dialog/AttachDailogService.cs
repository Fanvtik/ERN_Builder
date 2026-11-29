using ERN_Builder.Interface.Dialog;
using ERN_Builder.Interface.Repository;
using ERN_Builder.View.Windows;
using System.Windows;

namespace ERN_Builder.Service.Dialog
{
    public class AttachDailogService : IAttachDialog
    {
        private readonly ISignRepository _signRepository;
        private readonly IGraphRepository _graphRepository;

        public AttachDailogService(
            ISignRepository signRepository,
            IGraphRepository graphRepository)
        {
            _signRepository = signRepository;
            _graphRepository = graphRepository;
        }

        public Task<object?> ShowAsync()
        {
            var window = new AttachWindow(_signRepository, _graphRepository)
            {
                Owner = Application.Current?.MainWindow
            };

            var result = window.ShowDialog();

            return Task.FromResult(
                result == true ? window.SelectedItem : null);
        }
    }
}
