using System;
using System.Web;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NetNews.Models;
using NetNews.Services;

namespace NetNews.ViewModels;

public partial class HeadlinesViewModel : BaseViewModel
{
    private readonly INavigationService _navigationService;
    private readonly INewsService _newsService;

    [ObservableProperty]
    private NewsResult currentNews;

    [RelayCommand]
    public async void ItemSelected(object selectedItem)
    {
        var selectedArticle = selectedItem as Article;
        var url = HttpUtility.UrlEncode(selectedArticle.Url);
        await _navigationService.NavigateTo($"article-details?url={url}");
    }
    public HeadlinesViewModel(INewsService newsService, INavigationService navigationService) : base(navigationService)
    {
        _newsService = newsService;
        _navigationService = navigationService;
        CurrentNews = new NewsResult { Articles = new() };
    }

    public async Task Initialize(string scope) => 
        await Initialize(scope.ToLower() switch
        {
            "local" => NewsScope.Local,
            "global" => NewsScope.Global,
            "headlines" => NewsScope.Headlines,
            _ => NewsScope.Headlines
        });

    public async Task Initialize(NewsScope scope)
    {
        CurrentNews = await _newsService.GetNews(scope);
    }

}
