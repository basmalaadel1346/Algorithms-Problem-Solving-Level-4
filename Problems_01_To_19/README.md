# Date and Number Utilities in C#

A C# console application that implements calendar generation, date arithmetic, date comparisons, leap-year logic, and recursive number-to-words conversion entirely from scratch—without relying on built-in `DateTime` calculation helpers.

The project focuses on breaking complex calendar rules into small, reusable methods while optimizing multi-year calculations using year-jump arithmetic instead of day-by-day iteration.

## Requirements

- .NET SDK with support for C# 7.0 or later (.NET 8 recommended).
- Visual Studio, Visual Studio Code, or any compatible C# IDE.

## How to Run

This repository contains a standalone C# source file (`DateAndNumberUtilities.cs`) without a `.csproj` project file.

To run the application:

1. Create a new C# Console Application:
   ```bash
   dotnet new console
   ```
2. Replace the contents of `Program.cs` with the contents of `DateAndNumberUtilities.cs`.
3. Run the application:
   ```bash
   dotnet run
   ```

Alternatively, open the source file in Visual Studio and run it using `F5`.

## Project Structure

```text
DateAndNumberUtilities/
│
├── DateAndNumberUtilities.cs
└── README.md
```

All methods, the `Date` struct, and the interactive console menu are intentionally kept inside one `Program` class to keep the exercise focused on problem-solving, algorithm implementation, and clean method decomposition rather than multi-project architecture.

## What the Program Does

The `Main()` method runs an interactive loop displaying a numbered menu (`0`–`15`). Selecting any option invokes a dedicated `Print...()` handler that validates console input, calls the underlying utility methods, and formats the output.

| Option | Handler Method | Description |
| :--- | :--- | :--- |
| `1` | `PrintNumberInWords()` | Converts a non-negative integer (`0` to `2,147,483,647`) into English text. |
| `2` | `PrintLeapYear()` | Checks whether a given year is a leap year. |
| `3` | `PrintDataForYear()` | Displays total days, hours, minutes, and seconds in a given year. |
| `4` | `PrintDataOfMonth()` | Displays total days, hours, minutes, and seconds in a given month and year. |
| `5` | `PrintDayName()` | Computes and prints the weekday name (Sunday–Saturday) for any valid date. |
| `6` | `PrintYearCalendar()` | Renders formatted monthly calendars for all 12 months of a given year. |
| `7` | `PrintNumberOfDaysFromBeginningOfYear()` | Calculates the 1-based ordinal day number of a date within its year. |
| `8` | `PrintDateFromDayOrderInYear()` | Converts a 1-based ordinal day number (`1`–`365`/`366`) back into a `Date`. |
| `9` | `PrintDateAfterAddDays()` | Computes the resulting date after adding $N$ days to a starting date. |
| `10` | `PrintDateComparison()` | Determines whether `date1` is before, equal to, or after `date2`. |
| `11` | `PrintCheckLastDayOfMonthOrYear()` | Checks whether a date falls on the last day of its month and/or year. |
| `12` | `PrintDateAfterIncreasingOneDay()` | Advances a given date by exactly one calendar day. |
| `13` | `PrintDifferenceInDays()` | Calculates the exact day difference between two dates. |
| `14` | `PrintYourAgeInDays()` | Calculates age in days from a birth date up to the current system date. |
| `15` | `PrintDifferenceDetails()` | Displays day difference, inclusive end-day difference, and difference in minutes when `date1` precedes `date2`. |
| `0` | — | Exits the application. |

## Example Output

### Interactive Menu & Date Arithmetic

```text
--- Date & Number Utilities ---
1. Number to Words
2. Check Leap Year
3. Year Time Breakdown
4. Month Time Breakdown
5. Get Day Name
6. Print Year Calendar
7. Days Since Beginning of Year
8. Date From Day Order in Year
9. Date After Adding Days
10. Compare Dates
11. Check Last Day of Month/Year
12. Increase Date by 1 Day
13. Difference in Days Between Two Dates
14. Calculate Your Age in Days
15. Date Difference Details (Days & Minutes)
0. Exit
Choose an option: 9

Enter a year: 2026
Enter a month (1-12): 12
Enter a day: 6
Enter the number of days to add: 400

The date after adding 400 days to 6/12/2026 is 10/1/2028.
```

### Calendar Output (`PrintMonthCalendar`)

```text
Calendar for 2/2024:
Sun Mon Tue Wed Thu Fri Sat
                  1   2   3
  4   5   6   7   8   9  10
 11  12  13  14  15  16  17
 18  19  20  21  22  23  24
 25  26  27  28  29
```

## Implemented Operations

### 1. Number-to-Words Conversion

| Method | Description |
| :--- | :--- |
| `TextNumber()` | Handles `0` and negative sign formatting, delegating positive decomposition to `TextNumberRecursive()`. |
| `TextNumberRecursive()` | Recursively breaks numbers into billions, millions, thousands, hundreds, tens, and units/teens. |

### 2. Calendar & Time Breakdown

| Method | Description |
| :--- | :--- |
| `IsLeapYear()` | Returns `true` if a year is divisible by `4` and not `100`, or divisible by `400`. |
| `CountDaysInYear()` | Returns `366` for leap years and `365` otherwise. |
| `CountDaysInMonth()` | Returns exact days in a month (`29` in February for leap years, `0` for invalid months). |
| `GetDayOfWeekOrder()` | Computes a `0`–`6` weekday index (`0 = Sunday`) using Gregorian calendar congruence. |
| `GetDayName()` | Maps the weekday index to its English name via `DayNames`. |
| `CountHours()`, `CountMinutes()`, `CountSeconds()` | Convert day counts into hours, minutes, and seconds. |
| `PrintMonthCalendar()`, `PrintYearCalendar()` | Align the first day of each month under its weekday column and print formatted grids. |

### 3. Date Arithmetic & Ordinal Conversions

| Method | Description |
| :--- | :--- |
| `GetNumberOfDaysFromBeginningOfYear()` | Sums full preceding months and adds the current day to return the 1-based day order (`1`–`366`). |
| `GetDateFromDayOrderInYear()` | Subtracts month lengths sequentially from a day order to reconstruct `{ Year, Month, Day }`. |
| `AddDaysToDate()` | Adds $N$ days to a date by jumping across full years before resolving the remaining day order. |
| `IncreaseDateByOneDay()` | Returns a new `Date` incremented by one day, handling month-end and `31/12` year-end rollovers. |

### 4. Date Comparisons & Differences

| Method | Returns `true` when... |
| :--- | :--- |
| `IsDate1BeforeDate2()` | `date1` occurs chronologically earlier than `date2`. |
| `IsDate1EqualDate2()` | `date1` and `date2` have identical `Year`, `Month`, and `Day` values. |
| `IsLastDayOfMonth()` | `date.Day` equals `CountDaysInMonth(date.Year, date.Month)`. |
| `IsLastDayOfYear()` | `date.Month == 12` and `date.Day == 31`. |

| Method | Description |
| :--- | :--- |
| `DifferenceInDays()` | Computes the absolute day count between two dates, with an optional `includeEndDay` flag. |
| `CalculateAgeInDays()` | Computes the number of days between a birth date and `GetSystemDate()`. |

## Complexity Analysis: Year-Jump vs. Day-by-Day Iteration

A naive implementation of `AddDaysToDate()` or `DifferenceInDays()` increments a date one day at a time (`IncreaseDateByOneDay()`), which scales linearly with the total number of days.

Let:
- $D$ = total number of days added or separating two dates.
- $Y$ = number of years spanned ($Y \approx D / 365.25$).

| Operation | Naive Day-by-Day Approach | Year-Jump Implementation | Auxiliary Space |
| :--- | :--- | :--- | :--- |
| `AddDaysToDate()` | $O(D)$ | $O(Y)$ (at most $Y$ year iterations + $12$ month checks) | $O(1)$ |
| `DifferenceInDays()` | $O(D)$ | $O(Y)$ (at most $Y$ year iterations + $24$ month checks) | $O(1)$ |

### Why Is It Faster?

1. **`AddDaysToDate()`:** Converts the starting date into its ordinal day of the year, adds `daysToAdd`, subtracts `CountDaysInYear()` one full year at a time, and resolves the final month and day in at most 12 steps via `GetDateFromDayOrderInYear()`.
2. **`DifferenceInDays()`:** Orders the two dates chronologically, sums `CountDaysInYear()` for the years between them, and adds `(endDays - startDays)` directly.

## Input Validation and Edge Cases

The application guards against invalid console inputs and boundary conditions:

| Scenario | Behavior |
| :--- | :--- |
| Non-numeric input or out-of-range integer in `ReadIntegerFromConsole()` | Re-prompts the user until a valid integer within `[minValue, maxValue]` is entered. |
| Invalid day for a given month/year (e.g., `29/2/2025` or `31/4/2026`) | `ReadDateFromConsole()` dynamically bounds `day` to `CountDaysInMonth(year, month)`. |
| Out-of-range `dayOrder` in `GetDateFromDayOrderInYear()` | Throws `ArgumentOutOfRangeException` if `dayOrder < 1` or exceeds `365`/`366`. |
| Future birth date in `PrintYourAgeInDays()` | Detects `IsDate1BeforeDate2(today, birthDate)` and prints a warning instead of a misleading day count. |
| `date1` not before `date2` in `PrintDifferenceDetails()` | Prints a notice and exits early without computing negative minute durations. |
| Year-end rollover in `IncreaseDateByOneDay()` | `31/12/YYYY` cleanly transitions to `1/1/(YYYY + 1)`. |

## Design Decisions

- **Immutable `Date` returns:** Transformation methods (`AddDaysToDate`, `IncreaseDateByOneDay`) return a new `Date` instance rather than mutating the caller's struct.
- **`Date.ToString()` override:** Formats dates consistently as `Day/Month/Year` across all console output.
- **Static lookup tables:** `UnitsAndTeens`, `Tens`, `DaysInMonths`, and `DayNames` are allocated once as `private static readonly` arrays rather than recreated per method call.
- **Order-independent `DifferenceInDays()`:** Automatically normalizes `startDate` and `endDate` so the day difference is always non-negative regardless of argument order.
- **Separation of logic and I/O:** Core calculation methods return values without writing to `Console`, while `Print...()` methods handle user prompts and formatting.

## Adding a New Utility

To extend the project:

1. Implement the pure calculation method(s) in `DateAndNumberUtilities.cs`.
2. Add a corresponding `Print...()` method to handle console input and output formatting.
3. Register the new option in the `Main()` menu and `switch` block, updating the upper bound in `ReadIntegerFromConsole()`.