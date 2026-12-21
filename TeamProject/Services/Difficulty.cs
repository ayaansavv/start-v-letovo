namespace TeamProject.Services;

public static class Difficulty
{
    public const string Easy = "лёгкий";
    public const string Medium = "средний";
    public const string Hard = "сложный";

    public static int Level(int position) => position <= 3 ? 1 : position <= 5 ? 2 : 3;

    public static string Title(int level) => level switch
    {
        1 => Easy,
        2 => Medium,
        _ => Hard,
    };
}
