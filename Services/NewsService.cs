using System;
using System.Net.Http.Json;
using NetNews.Models;

namespace NetNews.Services;

public class NewsService : INewsService
{
    private const string BaseUrl = "https://newsapi.org/v2";
    private readonly HttpClient _httpClient;

    public NewsService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    private static string Headlines => $"{BaseUrl}/top-headlines?country=us&apiKey={Settings.NewsApiKey}";
    private static string Local => $"{BaseUrl}/everything?q=local&apiKey={Settings.NewsApiKey}";
    private static string Global => $"{BaseUrl}/everything?q=global&apiKey={Settings.NewsApiKey}";

    private string GetUrl(NewsScope scope) => scope switch
    {
        NewsScope.Headlines => Headlines,
        NewsScope.Global => Global,
        NewsScope.Local => Local,
        _ => throw new Exception("Undefined scope")
    };

    public async Task<NewsResult> GetNews(NewsScope scope)
    {
        NewsResult newsResult;
        string url = GetUrl(scope);

        try
        {
            newsResult = await _httpClient.GetFromJsonAsync<NewsResult>(url);
        }
        catch(Exception ex)
        {
            newsResult = new()
            {
                Articles = new ()
                {
                    new Article()
                    {
                        Title = "Error fetching news",
                        Description = ex.Message
                    }
                }
            };
        }

        return newsResult;
    }

}
