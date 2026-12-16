namespace Desktop.Services.Abstractions.Interfaces;

public interface IPathPicker {
  public Task<string?> PickTextFileAsync(string temp_path);
}