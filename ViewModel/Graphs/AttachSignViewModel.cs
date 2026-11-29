using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ERN_Builder.Interface.Repository;
using ERN_Builder.Model.Graph;
using ERN_Builder.Model.Sign;
using System.Collections.ObjectModel;

namespace ERN_Builder.ViewModel.Graphs
{
	public partial class AttachViewModel : ObservableObject
	{
		private readonly ISignRepository _repository;
		private readonly Node _node;

		private readonly List<Sign> _originalSigns;

		[ObservableProperty]
		private ObservableCollection<Sign> signs = new();

		[ObservableProperty]
		private ObservableCollection<Sign> attachedSigns = new();

		[ObservableProperty]
		private Sign? selectedSign;

		[ObservableProperty]
		private Sign? selectedAttachedSign;

		public bool DialogResult { get; private set; }

		public Action? CloseAction { get; set; }

		public AttachViewModel(
			ISignRepository repository,
			Node node)
		{
			_repository = repository;
			_node = node;

			_originalSigns = node.Signs.ToList();

			AttachedSigns = new ObservableCollection<Sign>(_originalSigns);
		}

		public async Task LoadAsync()
		{
			var allSigns = await _repository.GetAllAsync();

			Signs = new ObservableCollection<Sign>(
				allSigns.Where(s => !AttachedSigns.Any(a => a.Id == s.Id)));
		}

		[RelayCommand]
		private void Attach()
		{
			if (SelectedSign == null)
				return;

			AttachedSigns.Add(SelectedSign);
			Signs.Remove(SelectedSign);

			SelectedSign = null;
		}

		[RelayCommand]
		private void Detach()
		{
			if (SelectedAttachedSign == null)
				return;

			Signs.Add(SelectedAttachedSign);
			AttachedSigns.Remove(SelectedAttachedSign);

			SelectedAttachedSign = null;
		}

		[RelayCommand]
		private async Task Save()
		{
			_node.Signs.Clear();

			foreach (var sign in AttachedSigns)
				_node.Signs.Add(sign);

			DialogResult = true;
			CloseAction?.Invoke();
			await _repository.UpdateNodeSignsAsync(
		   _node.Id,
		   _node.Signs.Select(s => s.Id));

		}

		[RelayCommand]
		private void Cancel()
		{
			DialogResult = false;
			CloseAction?.Invoke();
		}
	}
}