using ReactiveUI;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Disposables;
using ReactiveUI.Primitives.Signals;

namespace Desktop.ViewModels.Abstractions;

public abstract class BasePageViewModel : ReactiveObject, IActivatableViewModel, IDisposable {
  public ViewModelActivator Activator { get; } = new();
  protected MultipleDisposable Subscriptions { get; } = new();
  
  protected ReactiveCommand<RxVoid, RxVoid> AppearingCommand { get; }
  protected ReactiveCommand<RxVoid, RxVoid> DisappearingCommand { get; }

  #region Initialization
  
  public BasePageViewModel() {
    DisappearingCommand = ReactiveCommand.CreateFromTask(Disappearing);

    AppearingCommand = ReactiveCommand.CreateFromObservable(() =>
      Signal.FromAsync(OnAppearing)
            .TakeUntil(
              DisappearingCommand.IsExecuting.Skip(1).Where(is_executing => is_executing)
            )
    );

    AppearingCommand
      .ThrownExceptions
      .SelectMany(_ => {
          return Signal.FromAsync(async () => {
            await Microsoft.Maui.Controls.Application.Current!.Windows[0].Page!.DisplayAlertAsync(
              "Ошибка",
              "Произошла ошибка при загрузке страницы!",
              "Закрыть"
            );
            
            return RxVoid.Default;
          });
        }
      )
      .Subscribe()
      .DisposeWith(Subscriptions);
    
    DisappearingCommand
      .ThrownExceptions
      .SelectMany(_ => {
        return Signal.FromAsync(async () => {
          // TODO

          return RxVoid.Default;
        });
      })
      .Subscribe()
      .DisposeWith(Subscriptions);
    
    this.WhenActivated(disposables => {
      Scope.Create(() => {
             DisappearingCommand.Execute()
                                .Subscribe(
                                  _ => { },
                                  ex => {
                                    // TODO
                                  });
           })
           .DisposeWith(disposables);
      
      OnActivated(disposables);
    });
  }

  protected virtual void OnActivated(MultipleDisposable disposables) {
    // ignore
  }
  
  protected virtual Task<RxVoid> OnAppearing(CancellationToken cancellationToken) {
    return Task.FromResult(RxVoid.Default); // ignore
  }

  protected virtual Task<RxVoid> Disappearing(CancellationToken cancellationToken) {
    return Task.FromResult(RxVoid.Default); // ignore
  }

  public virtual void Dispose() {
    Subscriptions.Dispose();
  }

  #endregion
}