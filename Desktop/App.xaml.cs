namespace Desktop;

public partial class App : Microsoft.Maui.Controls.Application {
  private readonly AppShell _shell;

  public App(IServiceProvider services) {
    InitializeComponent();
    _shell = services.GetRequiredService<AppShell>();
  }

  protected override Window CreateWindow(IActivationState? activationState) => new(_shell);
}