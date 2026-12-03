using Desktop.Models;
using Desktop.PageModels;

namespace Desktop.Pages;

public partial class MainPage : ContentPage {
  public MainPage(MainPageModel model) {
    InitializeComponent();
    BindingContext = model;
  }
}