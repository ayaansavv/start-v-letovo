namespace TeamProject.Services;

public static class SchoolCalendar
{
    public static DateOnly NextSchoolStart(DateOnly today)
    {
        var thisYear = new DateOnly(today.Year, 9, 1);
        return today <= thisYear ? thisYear : thisYear.AddYears(1);
    }

    public static int DaysUntilSchool(DateOnly today) =>
        NextSchoolStart(today).DayNumber - today.DayNumber;

    public static DateOnly TodayInMoscow(DateTime utcNow) =>
        DateOnly.FromDateTime(utcNow.AddHours(3));
}
