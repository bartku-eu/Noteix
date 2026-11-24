using CommunityToolkit.Mvvm.ComponentModel;
using Noteix.Core;
namespace Noteix.Editor;

public sealed record EditorViewState(int Caret, int SelectionStart, int SelectionLength, double Horizontal, double Vertical);

public partial class EditorPanel : ObservableObject
{
    [ObservableProperty] private DocumentBuffer? buffer;
    private readonly NavigationHistory<DocumentBuffer> history = new();
    private readonly Dictionary<DocumentBuffer, EditorViewState> positions = [];
    public event Action? RestoreRequested;
    public void Restore(DocumentBuffer document, EditorViewState state) { Remember(document, state); Buffer = document; Remember(document, state); RestoreRequested?.Invoke(); }
    public IReadOnlyList<DocumentBuffer> History => history.Items;
    public int HistoryIndex => history.Index;
    public void RestoreHistory(IEnumerable<DocumentBuffer> documents, int index) { history.Restore(documents, index); Changed(); }
    public IEnumerable<KeyValuePair<DocumentBuffer, EditorViewState>> Positions => positions;
    public bool CanBack => history.CanBack;
    public bool CanForward => history.CanForward;
    public EditorViewState? Position(DocumentBuffer document) => positions.GetValueOrDefault(document);
    public void Remember(DocumentBuffer document, EditorViewState state) => positions[document] = state;
    public void Navigate(DocumentBuffer document) { Buffer = document; history.Visit(document); Changed(); }
    public void Move(int direction) { if (history.Move(direction) is { } document) Buffer = document; Changed(); }
    public void Forget(DocumentBuffer document) { positions.Remove(document); history.Remove(document); if (Buffer == document) Buffer = null; Changed(); }
    public void Clear() { foreach (var document in positions.Keys.ToArray()) Forget(document); Buffer = null; }
    private void Changed() { OnPropertyChanged(nameof(CanBack)); OnPropertyChanged(nameof(CanForward)); }
}
