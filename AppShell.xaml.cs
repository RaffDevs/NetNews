using NetNews.ViewModels;

namespace NetNews;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute("article-details", typeof(ArticleDetailsView));
	}
}
