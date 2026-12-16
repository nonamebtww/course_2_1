using UIKit;
using Foundation;
using Desktop.Services.Abstractions.Interfaces;

namespace Desktop.Mac.Services;

public class PathPicker : IPathPicker {
  public Task<string?> PickTextFileAsync(string temp_path) {
    var tcs = new TaskCompletionSource<string?>();
    
    //
    var picker = new UIDocumentPickerViewController([NSUrl.FromFilename(temp_path)], asCopy: true);

    picker.DidPickDocumentAtUrls += (_, events) => {
      tcs.TrySetResult(events.Urls.FirstOrDefault()?.Path);
    };

    picker.WasCancelled += (_, _) => {
      tcs.TrySetResult(null);
    };
    
    Platform
      .GetCurrentUIViewController()?
      .PresentViewController(
        picker,
        animated: true,
        completionHandler: null
      );

    return tcs.Task;
  }
}