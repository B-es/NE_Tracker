using NeTracker.Data;

namespace NeTracker;

public partial class HistoryWindow
{
    public sealed class SessionRow
    {
        public long Id { get; init; }
        public string Started { get; init; } = "";
        public int Attempts { get; init; }
        public string BestStage { get; init; } = "";
        public string PreState { get; init; } = "";
        public string PostNote { get; init; } = "";
        public string Status { get; init; } = "";
        public SessionSummary Summary { get; init; } = null!;
    }

    public sealed class AttemptRow
    {
        public int Ordinal { get; init; }
        public string Stage { get; init; } = "";
        public int Lives { get; init; }
        public string Causes { get; init; } = "";
        public string Duration { get; init; } = "";
    }
}
