using NetNews.ViewModels;

namespace NetNews.Views;

public partial class HeadlinesView : ContentPage
{
	private readonly HeadlinesViewModel _viewModel;
	public HeadlinesView(HeadlinesViewModel viewModel)
	{
		_viewModel = viewModel;
		InitializeComponent();
		Task.Run(async () => await Initialize(GetScopeFromRoute()));
	}

	private async Task Initialize(string scope)
	{
		BindingContext = _viewModel;
		await _viewModel.Initialize(scope);
	}

	private string GetScopeFromRoute()
	{
		var route = Shell.Current.CurrentState.Location.OriginalString.Split("/").LastOrDefault();
		return route ?? "headlines";
	}
}