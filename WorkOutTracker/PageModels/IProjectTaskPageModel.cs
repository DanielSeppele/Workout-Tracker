using CommunityToolkit.Mvvm.Input;
using WorkOutTracker.Models;

namespace WorkOutTracker.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}