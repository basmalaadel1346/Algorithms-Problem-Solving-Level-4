using System;

public class Program
{
    public struct Date
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int Day { get; set; }

        public override string ToString() => $"{Day}/{Month}/{Year}";
    }

    private static readonly string[] UnitsAndTeens =
    {
        "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten",
        "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"
    };

    private static readonly string[] Tens =
    {
        "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"
    };

    private static readonly int[] DaysInMonths =
    {
        31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31
    };

    private static readonly string[] DayNames =
    {
        "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"
    };

    public static int ReadIntegerFromConsole(string message, int minValue = int.MinValue, int maxValue = int.MaxValue)
    {
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out int number) && number >= minValue && number <= maxValue)
            {
                return number;
            }

            Console.WriteLine($"Input must be between {minValue} and {maxValue}. Please try again.");
        }
    }

    public static Date ReadDateFromConsole()
    {
        int year = ReadIntegerFromConsole("Enter a year: ", 1, int.MaxValue);
        int month = ReadIntegerFromConsole("Enter a month (1-12): ", 1, 12);
        int day = ReadIntegerFromConsole("Enter a day: ", 1, CountDaysInMonth(year, month));

        return new Date { Year = year, Month = month, Day = day };
    }

    public static Date GetSystemDate()
    {
        DateTime now = DateTime.Now;
        return new Date { Year = now.Year, Month = now.Month, Day = now.Day };
    }

    public static string TextNumber(int number)
    {
        if (number < 0)
            return "minus " + TextNumberRecursive(-number);

        if (number == 0)
            return "zero";

        return TextNumberRecursive(number);
    }

    private static string TextNumberRecursive(int number)
    {
        if (number == 0)
            return "";

        if (number <= 19)
            return UnitsAndTeens[number - 1];

        if (number <= 99)
            return Tens[number / 10 - 2] + (number % 10 == 0 ? "" : "-" + TextNumberRecursive(number % 10));

        if (number <= 999)
            return TextNumberRecursive(number / 100) + " hundred" + (number % 100 == 0 ? "" : " and " + TextNumberRecursive(number % 100));

        if (number <= 999999)
            return TextNumberRecursive(number / 1000) + " thousand" + (number % 1000 == 0 ? "" : " " + TextNumberRecursive(number % 1000));

        if (number <= 999999999)
            return TextNumberRecursive(number / 1000000) + " million" + (number % 1000000 == 0 ? "" : " " + TextNumberRecursive(number % 1000000));

        return TextNumberRecursive(number / 1000000000) + " billion" + (number % 1000000000 == 0 ? "" : " " + TextNumberRecursive(number % 1000000000));
    }

    public static bool IsLeapYear(int year)
    {
        return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
    }

    public static int CountDaysInYear(int year)
    {
        return IsLeapYear(year) ? 366 : 365;
    }

    public static int CountDaysInMonth(int year, int month)
    {
        if (month < 1 || month > 12)
            return 0;

        return month == 2 ? (IsLeapYear(year) ? 29 : 28) : DaysInMonths[month - 1];
    }

    public static int GetDayOfWeekOrder(int year, int month, int day)
    {
        int a = (14 - month) / 12;
        int y = year - a;
        int m = month + 12 * a - 2;

        return (day + y + (y / 4) - (y / 100) + (y / 400) + ((31 * m) / 12)) % 7;
    }

    public static string GetDayName(int year, int month, int day)
    {
        return DayNames[GetDayOfWeekOrder(year, month, day)];
    }

    public static int CountHours(int numberOfDays) => numberOfDays * 24;
    public static int CountMinutes(int numberOfHours) => numberOfHours * 60;
    public static int CountSeconds(int numberOfMinutes) => numberOfMinutes * 60;

    public static int GetNumberOfDaysFromBeginningOfYear(int year, int month, int day)
    {
        int numberOfDays = 0;
        for (int i = 1; i < month; i++)
        {
            numberOfDays += CountDaysInMonth(year, i);
        }

        return numberOfDays + day;
    }

    public static Date GetDateFromDayOrderInYear(int year, int dayOrder)
    {
        int maxDays = CountDaysInYear(year);
        if (dayOrder < 1 || dayOrder > maxDays)
        {
            throw new ArgumentOutOfRangeException(nameof(dayOrder), $"Day order must be between 1 and {maxDays} for year {year}.");
        }

        int remainingDays = dayOrder;
        int month = 1;
        int daysInCurrentMonth;

        while (remainingDays > (daysInCurrentMonth = CountDaysInMonth(year, month)))
        {
            remainingDays -= daysInCurrentMonth;
            month++;
        }

        return new Date { Year = year, Month = month, Day = remainingDays };
    }

    public static Date AddDaysToDate(Date date, int daysToAdd)
    {
        int totalDaysFromBeginning = GetNumberOfDaysFromBeginningOfYear(date.Year, date.Month, date.Day) + daysToAdd;
        int daysInYear;

        while (totalDaysFromBeginning > (daysInYear = CountDaysInYear(date.Year)))
        {
            totalDaysFromBeginning -= daysInYear;
            date.Year++;
        }

        return GetDateFromDayOrderInYear(date.Year, totalDaysFromBeginning);
    }

    public static bool IsDate1BeforeDate2(Date date1, Date date2)
    {
        if (date1.Year != date2.Year)
            return date1.Year < date2.Year;

        if (date1.Month != date2.Month)
            return date1.Month < date2.Month;

        return date1.Day < date2.Day;
    }

    public static bool IsDate1EqualDate2(Date date1, Date date2) =>
        date1.Year == date2.Year && date1.Month == date2.Month && date1.Day == date2.Day;

    public static bool IsLastDayOfMonth(Date date) => date.Day == CountDaysInMonth(date.Year, date.Month);

    public static bool IsLastDayOfYear(Date date) => date.Month == 12 && date.Day == 31;

    public static Date IncreaseDateByOneDay(Date date)
    {
        if (IsLastDayOfYear(date))
            return new Date { Year = date.Year + 1, Month = 1, Day = 1 };

        if (IsLastDayOfMonth(date))
            return new Date { Year = date.Year, Month = date.Month + 1, Day = 1 };

        return new Date { Year = date.Year, Month = date.Month, Day = date.Day + 1 };
    }

    public static int DifferenceInDays(Date date1, Date date2, bool includeEndDay = false)
    {
        bool isDate1Before = IsDate1BeforeDate2(date1, date2);
        Date startDate = isDate1Before ? date1 : date2;
        Date endDate = isDate1Before ? date2 : date1;

        int startDays = GetNumberOfDaysFromBeginningOfYear(startDate.Year, startDate.Month, startDate.Day);
        int endDays = GetNumberOfDaysFromBeginningOfYear(endDate.Year, endDate.Month, endDate.Day);

        int totalDays = 0;
        for (int year = startDate.Year; year < endDate.Year; year++)
        {
            totalDays += CountDaysInYear(year);
        }

        int difference = totalDays + (endDays - startDays);
        return includeEndDay ? difference + 1 : difference;
    }

    public static int CalculateAgeInDays(Date birthDate)
    {
        Date today = GetSystemDate();
        return DifferenceInDays(birthDate, today);
    }

    public static void PrintNumberInWords()
    {
        int number = ReadIntegerFromConsole("Enter an integer between 0 and 2147483647: ", 0, int.MaxValue);
        Console.WriteLine(TextNumber(number));
    }

    public static void PrintLeapYear()
    {
        int year = ReadIntegerFromConsole("Enter a year to check if it is a leap year: ", 1, int.MaxValue);
        Console.WriteLine(IsLeapYear(year) ? $"{year} is a leap year." : $"{year} is not a leap year.");
    }

    public static void PrintDataForYear()
    {
        int year = ReadIntegerFromConsole("Enter a year to get its time breakdown: ", 1, int.MaxValue);
        int days = CountDaysInYear(year);
        int hours = CountHours(days);
        int minutes = CountMinutes(hours);
        int seconds = CountSeconds(minutes);

        Console.WriteLine($"Year {year} has {days:N0} days, {hours:N0} hours, {minutes:N0} minutes, and {seconds:N0} seconds.");
    }

    public static void PrintDataOfMonth()
    {
        int year = ReadIntegerFromConsole("Enter a year: ", 1, int.MaxValue);
        int month = ReadIntegerFromConsole("Enter a month (1-12): ", 1, 12);

        int daysInMonth = CountDaysInMonth(year, month);
        int hoursInMonth = CountHours(daysInMonth);
        int minutesInMonth = CountMinutes(hoursInMonth);
        int secondsInMonth = CountSeconds(minutesInMonth);

        Console.WriteLine($"Year {year}, Month {month} has {daysInMonth:N0} days, {hoursInMonth:N0} hours, {minutesInMonth:N0} minutes, and {secondsInMonth:N0} seconds.");
    }

    public static void PrintDayName()
    {
        Date date = ReadDateFromConsole();
        string dayName = GetDayName(date.Year, date.Month, date.Day);
        Console.WriteLine($"The day {date} is a {dayName}.");
    }

    public static void PrintMonthCalendar(int year, int month)
    {
        int daysInMonth = CountDaysInMonth(year, month);
        int startDayIndex = GetDayOfWeekOrder(year, month, 1);

        Console.WriteLine($"Calendar for {month}/{year}:");
        Console.WriteLine("Sun Mon Tue Wed Thu Fri Sat");

        for (int i = 0; i < startDayIndex; i++)
        {
            Console.Write("    ");
        }

        for (int day = 1; day <= daysInMonth; day++)
        {
            Console.Write($"{day,3} ");
            if ((startDayIndex + day) % 7 == 0)
            {
                Console.WriteLine();
            }
        }

        Console.WriteLine();
    }

    public static void PrintYearCalendar()
    {
        int year = ReadIntegerFromConsole("Enter a year: ", 1, int.MaxValue);
        Console.WriteLine($"Calendar for the year {year}:");

        for (int month = 1; month <= 12; month++)
        {
            PrintMonthCalendar(year, month);
            Console.WriteLine();
        }
    }

    public static void PrintDateFromDayOrderInYear()
    {
        int year = ReadIntegerFromConsole("Enter a year: ", 1, int.MaxValue);
        int maxDays = CountDaysInYear(year);
        int dayOrder = ReadIntegerFromConsole($"Enter a day order (1-{maxDays}): ", 1, maxDays);

        Date date = GetDateFromDayOrderInYear(year, dayOrder);
        Console.WriteLine($"The date corresponding to day order {dayOrder} in the year {year} is {date}.");
    }

    public static void PrintNumberOfDaysFromBeginningOfYear()
    {
        Date date = ReadDateFromConsole();
        int numberOfDays = GetNumberOfDaysFromBeginningOfYear(date.Year, date.Month, date.Day);
        Console.WriteLine($"The number of days from the beginning of the year {date.Year} to {date} is {numberOfDays:N0} days.");
    }

    public static void PrintDateAfterAddDays()
    {
        Date date = ReadDateFromConsole();
        int daysToAdd = ReadIntegerFromConsole("Enter the number of days to add: ", 0, int.MaxValue);
        Date newDate = AddDaysToDate(date, daysToAdd);
        Console.WriteLine($"The date after adding {daysToAdd:N0} days to {date} is {newDate}.");
    }

    public static void PrintDateComparison()
    {
        Console.WriteLine("Enter the first date:");
        Date date1 = ReadDateFromConsole();
        Console.WriteLine("Enter the second date:");
        Date date2 = ReadDateFromConsole();

        if (IsDate1BeforeDate2(date1, date2))
        {
            Console.WriteLine($"{date1} is before {date2}.");
        }
        else if (IsDate1EqualDate2(date1, date2))
        {
            Console.WriteLine($"{date1} is equal to {date2}.");
        }
        else
        {
            Console.WriteLine($"{date1} is after {date2}.");
        }
    }

    public static void PrintCheckLastDayOfMonthOrYear()
    {
        Date date = ReadDateFromConsole();
        Console.WriteLine(IsLastDayOfMonth(date) ? $"{date} is the last day of the month." : $"{date} is not the last day of the month.");
        Console.WriteLine(IsLastDayOfYear(date) ? $"{date} is the last day of the year." : $"{date} is not the last day of the year.");
    }

    public static void PrintDateAfterIncreasingOneDay()
    {
        Date date = ReadDateFromConsole();
        Date newDate = IncreaseDateByOneDay(date);
        Console.WriteLine($"The date after increasing {date} by 1 day is {newDate}.");
    }

    public static void PrintDifferenceInDays()
    {
        Console.WriteLine("Enter the first date:");
        Date date1 = ReadDateFromConsole();
        Console.WriteLine("Enter the second date:");
        Date date2 = ReadDateFromConsole();

        int difference = DifferenceInDays(date1, date2);
        Console.WriteLine($"The difference in days between {date1} and {date2} is {difference:N0} days.");
    }

    public static void PrintYourAgeInDays()
    {
        Console.WriteLine("Enter your birth date:");
        Date birthDate = ReadDateFromConsole();
        Date today = GetSystemDate();

        if (IsDate1BeforeDate2(today, birthDate))
        {
            Console.WriteLine("Birth date cannot be in the future.");
            return;
        }

        int ageInDays = CalculateAgeInDays(birthDate);
        Console.WriteLine($"You are {ageInDays:N0} days old.");
    }

    public static void PrintDifferenceDetails()
    {
        Console.WriteLine("Enter the first date:");
        Date date1 = ReadDateFromConsole();
        Console.WriteLine("Enter the second date:");
        Date date2 = ReadDateFromConsole();

        if (!IsDate1BeforeDate2(date1, date2))
        {
            Console.WriteLine($"{date1} is not before {date2}.");
            return;
        }

        int difference = DifferenceInDays(date1, date2);
        int differenceIncludingEndDay = DifferenceInDays(date1, date2, true);
        int differenceInMinutes = CountMinutes(CountHours(difference));

        Console.WriteLine($"The difference in days between {date1} and {date2} is {difference:N0} days.");
        Console.WriteLine($"The difference in days (including the end day) is {differenceIncludingEndDay:N0} days.");
        Console.WriteLine($"The difference in minutes is {differenceInMinutes:N0} minutes.");
    }

    public static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n--- Date & Number Utilities ---");
            Console.WriteLine("1. Number to Words");
            Console.WriteLine("2. Check Leap Year");
            Console.WriteLine("3. Year Time Breakdown");
            Console.WriteLine("4. Month Time Breakdown");
            Console.WriteLine("5. Get Day Name");
            Console.WriteLine("6. Print Year Calendar");
            Console.WriteLine("7. Days Since Beginning of Year");
            Console.WriteLine("8. Date From Day Order in Year");
            Console.WriteLine("9. Date After Adding Days");
            Console.WriteLine("10. Compare Dates");
            Console.WriteLine("11. Check Last Day of Month/Year");
            Console.WriteLine("12. Increase Date by 1 Day");
            Console.WriteLine("13. Difference in Days Between Two Dates");
            Console.WriteLine("14. Calculate Your Age in Days");
            Console.WriteLine("15. Date Difference Details (Days & Minutes)");
            Console.WriteLine("0. Exit");

            int choice = ReadIntegerFromConsole("Choose an option: ", 0, 15);
            Console.WriteLine();

            if (choice == 0)
                break;

            switch (choice)
            {
                case 1: PrintNumberInWords(); break;
                case 2: PrintLeapYear(); break;
                case 3: PrintDataForYear(); break;
                case 4: PrintDataOfMonth(); break;
                case 5: PrintDayName(); break;
                case 6: PrintYearCalendar(); break;
                case 7: PrintNumberOfDaysFromBeginningOfYear(); break;
                case 8: PrintDateFromDayOrderInYear(); break;
                case 9: PrintDateAfterAddDays(); break;
                case 10: PrintDateComparison(); break;
                case 11: PrintCheckLastDayOfMonthOrYear(); break;
                case 12: PrintDateAfterIncreasingOneDay(); break;
                case 13: PrintDifferenceInDays(); break;
                case 14: PrintYourAgeInDays(); break;
                case 15: PrintDifferenceDetails(); break;
            }
        }
    }
}