using ERN_Builder.Model.Graph;



namespace ERN_Builder.Interface.Dialog
{
	public interface IAttachDialog
	{
		Task<bool> ShowAsync(Node node);
	}
}
