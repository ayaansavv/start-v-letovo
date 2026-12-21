using TeamProject.Data;

namespace TeamProject.Services;

public record StudyLink(string Kind, string Title, string? Url, string Note);

public static class StudyLinks
{
    private static readonly StudyLink[] MathLinks =
    [
        new("Курс", "Фоксфорд", "https://foxford.ru", "онлайн-курсы и учебник по школьной программе"),
        new("Курс", "Сириус.Курсы", "https://edu.sirius.online", "бесплатные курсы центра «Сириус» и олимпиадный тренажёр"),
        new("Задачи", "Школково", "https://shkolkovo.online", "банк задач с разбором и олимпиадная математика"),
        new("Задачи", "Задачи МЦНМО", "https://problems.ru", "задачи по темам с решениями, от простых до олимпиадных"),
    ];

    private static readonly StudyLink[] InformaticsLinks =
    [
        new("Курс", "Сириус.Курсы", "https://edu.sirius.online", "бесплатные курсы по Python и алгоритмам"),
        new("Курс", "«Поколение Python»: алгоритмы и структуры данных", "https://stepik.org/course/100575", "курс на Stepik"),
        new("Курс", "Фоксфорд", "https://foxford.ru", "онлайн-курсы по информатике и подготовка к олимпиадам"),
        new("Сайт", "Хендбук по Python от Яндекса", "https://academy.yandex.ru/handbook/python", "учебник с задачами"),
        new("Тесты", "SilverTests", "https://silvertests.ru", "тренажёры по информатике и задачи на Python"),
        new("Задачи", "Информатикс", "https://informatics.msk.ru", "задачи с автоматической проверкой"),
        new("Статья", "Алгоритмы на e-maxx", "https://e-maxx.ru/algo/", "разборы классических алгоритмов"),
    ];

    public static List<StudyLink> For(string subject, string title, string? readMoreUrl)
    {
        var links = new List<StudyLink>();
        if (!string.IsNullOrWhiteSpace(readMoreUrl))
            links.Add(new("Статья", "Материал от куратора", readMoreUrl, "ссылку добавил куратор темы"));

        var topic = TopicCatalog.Find(subject, title);
        var term = topic?.WikiTerm ?? title;
        links.Add(new("Статья", $"Википедия: {term}", WikiUrl(term), "определения, формулы и примеры"));
        if (topic is not null)
            links.Add(new("Книга", topic.Book, null, "найдите главу по теме в оглавлении"));

        links.AddRange(subject == Subjects.Informatics ? InformaticsLinks : MathLinks);
        return links;
    }

    public static string WikiUrl(string term) =>
        "https://ru.wikipedia.org/w/index.php?search=" + Uri.EscapeDataString(term);
}
