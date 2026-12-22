namespace TeamProject.Services;

public record SchoolLink(string Title, string Address, string Url, string Note);

public static class SchoolLinks
{
    public const string Phone = "8 800 100-51-15";
    public const string PhoneUrl = "tel:+78001005115";
    public const string Email = "ask@letovo.ru";
    public const string Address = "Москва, Зимёнковская ул., 3";

    public static readonly SchoolLink[] Social =
    [
        new("Telegram", "@letovonews", "https://t.me/letovonews", "новости и жизнь школы"),
        new("ВКонтакте", "letovoschool", "https://vk.com/letovoschool", "новости, фото и видео"),
        new("MAX", "канал школы", "https://max.ru/id9705052572_biz", "новости в мессенджере"),
        new("Дзен", "letovoschool", "https://dzen.ru/letovoschool", "статьи о школе"),
        new("Rutube", "канал школы", "https://rutube.ru/channel/29046875/", "видео о школе"),
        new("TikTok", "@letovoschool", "https://www.tiktok.com/@letovoschool", "короткие видео"),
    ];

    public static readonly SchoolLink[] Sites =
    [
        new("Сайт школы", "letovo.ru", "https://letovo.ru", "всё о Летово: учёба, пансион, поступление"),
        new("Образовательная модель", "letovo.ru", "https://letovo.ru/obrazovanie/obrazovatelnaya-model", "направления, предметы и учебные планы"),
        new("Новости", "letovo.ru", "https://letovo.ru/o-shkole/novosti", "что происходит в школе"),
        new("Личный кабинет", "elk.letovo.ru", "https://elk.letovo.ru", "заявка и этапы поступления"),
        new("Летово.Онлайн", "letovo.online", "https://letovo.online", "онлайн-проект школы"),
        new("Летово Игра", "letovogame.ru", "https://letovogame.ru", "летняя программа"),
        new("Летово Джуниор", "letovojunior.ru", "https://letovojunior.ru", "школа для младших"),
        new("Все ссылки Летово", "contacts.letovo.ru", "https://contacts.letovo.ru", "официальный список страниц школы"),
    ];
}
