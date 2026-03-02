using System;
using NetNews.Models;

namespace NetNews.Services;

public interface INewsService
{
    public Task<NewsResult> GetNews(NewsScope newsEnum);
}
