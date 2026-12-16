using WinRT.Interop;
using Windows.Storage.Pickers;
using Desktop.Services.Abstractions.Interfaces;

namespace Desktop.Windows.Services;

public class PathPicker : IPathPicker {
  public async Task<string?> PickTextFileAsync(string temp_path) {
    var picker = new FileSavePicker
    {
      SuggestedFileName = "graph.txt"
    };

    picker.FileTypeChoices.Add("Text", [".txt"]);

    InitializeWithWindow.Initialize(
      picker,
      WindowNative
        .GetWindowHandle(
          Microsoft.Maui.Controls.Application
            .Current!
            .Windows[0]
            .Handler!
            .PlatformView
        )
    );

    return (await picker.PickSaveFileAsync())?.Path;
  }
}