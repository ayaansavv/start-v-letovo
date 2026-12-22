using TeamProject.Data;

namespace TeamProject.Services;

public static class SubjectView
{
    public static string Css(string subject) => subject switch
    {
        Subjects.Geometry => "theme-geometry",
        Subjects.Informatics => "theme-informatics",
        _ => "theme-math",
    };

    public static string Glyph(string subject) => subject switch
    {
        Subjects.Geometry => "90°",
        Subjects.Informatics => "01",
        _ => "x²",
    };

    public static string Note(string subject) => subject switch
    {
        Subjects.Geometry => "Планиметрия, векторы и стереометрия",
        Subjects.Informatics => "Логика, Python и алгоритмы",
        _ => "Алгебра от делимости до логарифмов",
    };
}
