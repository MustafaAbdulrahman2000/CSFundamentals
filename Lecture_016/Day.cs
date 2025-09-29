using System;

namespace Lecture_016;

[Flags]
public enum Day
{
    MON = 0b_0000_0000,
    TUE = 0b_0000_0001,
    WED = 0b_0000_0010,
    THU = 0b_0000_0100,
    FRI = 0b_0000_1000,
    SAT = 0b_0001_0000,
    SUN = 0b_0010_0000,

    WEEKDAY = MON | TUE | WED | THU | FRI,
    WEEKEND = SAT | SUN
}
