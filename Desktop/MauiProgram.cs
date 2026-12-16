using Application;
using Application.Abstractions.Interfaces;
using CommunityToolkit.Maui;
using Desktop.Extensions;
using Desktop.Pages;
using Desktop.Services;
using Desktop.Services.Abstractions.Interfaces;
using Desktop.ViewModels;
using Domain.Models;
using Infrastructure.Services.Algorithms;
using Infrastructure.Services.Storage;
using Microsoft.Extensions.Logging;
using ReactiveUI.Builder;
using ReactiveUI.Primitives.Advanced;

namespace Desktop;

public static class MauiProgram {
  public static MauiApp CreateMauiApp() {
    var builder = MauiApp
                  .CreateBuilder()
                  .UseMauiApp<App>()
                  .UseMauiCommunityToolkit()
                  .UseReactiveUI(rx => {
                    rx.WithMaui();
                    rx.WithMauiConverters();
                    
                    rx.WithExceptionHandler(Witness.Create<Exception>(async _ => {
                      await "Произошла ошибка".ShowErrorOnThread();
                    }));
                  });

#if DEBUG
    builder.Logging.AddDebug();
    builder.Services.AddLogging(configure => configure.AddDebug());
#endif

    builder.Services.RegisterServices();
    builder.Services.RegisterViewModels();
    builder.Services.RegisterViews();

    return builder.Build();
  }

  private static void RegisterServices(this IServiceCollection services) {
    services.AddSingleton<IStorage, DefaultStorage>();
    services.AddSingleton<IShortestPathFinderFactory<PathResult, int>, ShortestPathFinderFactory>();

    services.AddSingleton<IShortestPathFinder<PathResult>>(provider =>
      provider.GetRequiredService<IShortestPathFinderFactory<PathResult, int>>().Create(1)
    );

    services.AddSingleton<IGraphManager<PathResult>, GraphManager>();

    #if WINDOWS
    services.AddTransient<IPathPicker, Desktop.Windows.Services.PathPicker>();
    #elif MACCATALYST
    services.AddTransient<IPathPicker, Desktop.Mac.Services.PathPicker>();
    #endif
  }

  private static void RegisterViewModels(this IServiceCollection services) {
    services.AddSingleton<GraphLayoutService>();
    services.AddSingleton<MainPageViewModel>();
  }

  private static void RegisterViews(this IServiceCollection services) {
    services.AddSingleton<MainPage>();
    services.AddSingleton<AppShell>();
  }
}