namespace NeTracker;

public static class StageInfo
{
    public static string Label(this Stage stage) =>
        stage == Stage.P
            ? (Loc.Current == UiLanguage.Ru ? "Р" : "H")
            : stage.ToString();

    public static int Rank(this Stage stage) => stage switch
    {
        Stage.P => 1,
        Stage.T => 2,
        Stage.S => 3,
        Stage.ST => 4,
        _ => 0,
    };

    public static Stage? FromRank(int rank) => rank switch
    {
        1 => Stage.P,
        2 => Stage.T,
        3 => Stage.S,
        4 => Stage.ST,
        _ => null,
    };

    public static Stage FromDb(string value) =>
        (Stage)System.Enum.Parse(typeof(Stage), value.Trim().ToUpperInvariant().Replace('Р', 'P'));
}
