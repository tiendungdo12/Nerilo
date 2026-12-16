using System.Collections.ObjectModel;

namespace Nerilo.Presentation.ViewModels;

public sealed class ModelProviderGroup
{
    public string Provider { get; init; } = string.Empty;
    public ObservableCollection<ModelOption> Models { get; } = new();
}