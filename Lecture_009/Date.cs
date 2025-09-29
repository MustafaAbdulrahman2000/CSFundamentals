namespace Lecture_009;

public class Date
{
    private static readonly int[] days365 = [0,31,28,31,30,31,30,31,31,30,31,30,31];
    private static readonly int[] days366 = [0,31,29,31,30,31,30,31,31,30,31,30,31];

    private readonly int _day = 1;
    private readonly int _month = 1;
    private readonly int _year = 1;

    public Date(int day, int month, int year)
    {
        var isLeap = (year % 4 == 0) && (year % 100 != 0 || year % 400 == 0);

        if (month >= 1 && month <= 12 && year >= 1 && year <= 9999)
        {
            int[] days = isLeap ? days366 : days365;
            
            if(day >= 1 && day <= days[month])
            {
                _day = day;
                _month = month;
                _year = year;
            }
        }  
    }
    public Date(int month, int year): this(1,month, year)
    {
        
    }
    public Date(int year): this(1,1,year)
    {

    }

    public string GetDate() => $"{_day.ToString().PadLeft(2,'0')}-{_month.ToString().PadLeft(2,'0')}-{_year.ToString().PadLeft(4,'0')}";
}
