using System;

namespace NetNews.ViewModels;

public interface INavigationService
{
    Task NavigateTo(string route);
    Task PushModal(Page page);
    Task PopModal();
}
