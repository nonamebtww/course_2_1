namespace Desktop.Extensions;

public static class StringExtensions {
  public static Task ShowAlert(this string message, string title, string cancel) {
    return Microsoft.Maui.Controls.Application.Current!.Windows[0].Page!.DisplayAlertAsync(title, message, cancel);
  }

  public static Task ShowAlertOnThread(this string message, string title, string cancel) {
    return MainThread.InvokeOnMainThreadAsync(() => {
      return ShowAlert(message, title, cancel);
    });
  }
  
  public static Task ShowError(this string message) {
    return message.ShowAlert("Ошибка", "Закрыть");
  }
  
  public static Task ShowErrorOnThread(this string message) {
    return message.ShowAlertOnThread("Ошибка", "Закрыть");
  }

  public static Task ShowInfo(this string message) {
    return message.ShowAlert("Сообщение", "Закрыть");
  }
  
  
  public static Task ShowInfoOnThread(this string message) {
    return message.ShowAlertOnThread("Сообщение", "Закрыть");
  }
}