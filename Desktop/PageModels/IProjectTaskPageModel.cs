using CommunityToolkit.Mvvm.Input;
using Desktop.Models;

namespace Desktop.PageModels;

public interface IProjectTaskPageModel {
  IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
  bool IsBusy { get; }
}