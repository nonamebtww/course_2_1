using Desktop.Pages;

namespace Desktop;

public partial class AppShell : Shell {
  public AppShell(MainPage mainPage) {
    InitializeComponent();
    Items.Add(new ShellContent {
      Title = "Graph Studio",
      Route = "graph",
      Content = mainPage
    });
  }
}