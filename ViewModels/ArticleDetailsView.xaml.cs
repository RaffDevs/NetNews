using System.Web;

namespace NetNews.ViewModels;

[QueryProperty("Url", "url")]
public partial class ArticleDetailsView : ContentPage
{
	public string Url
	{
		set
		{
			BindingContext = new UrlWebViewSource
			{
				Url = HttpUtility.UrlDecode(value)
			};
		}
	}
	public ArticleDetailsView()
	{
		InitializeComponent();
	}
}