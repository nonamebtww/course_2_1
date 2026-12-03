using Desktop.Models;

namespace Desktop.Pages;

public partial class ProjectDetailPage : ContentPage {
  public ProjectDetailPage(ProjectDetailPageModel model) {
    InitializeComponent();

    BindingContext = model;
  }
}