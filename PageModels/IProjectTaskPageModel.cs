using CommunityToolkit.Mvvm.Input;
using MauiApp14.Models;

namespace MauiApp14.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}