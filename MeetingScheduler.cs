using System;
using System.Collections.Generic;
using System.Linq;

public class Meeting {
    public int Start { get; set; }
    public int End { get; set; }
}

public class MeetingScheduler {
    public static bool CanAttendAllMeetings(List<Meeting> meetings) {
        if (meetings == null || meetings.Count == 0) {
            return true;
        }

        // Sort meetings by start time
        var sortedMeetings = meetings.OrderBy(m => m.Start).ToList();

        for (int i = 1; i < sortedMeetings.Count; i++) {
            if (sortedMeetings[i].Start < sortedMeetings[i - 1].End) {
                return false;
            }
        }

        return true;
    }

    // Test method
    public static void Main(string[] args) {
        var meetings1 = new List<Meeting> {
            new Meeting { Start = 9, End = 10 },
            new Meeting { Start = 10, End = 11 },
            new Meeting { Start = 11, End = 12 }
        };
        Console.WriteLine(CanAttendAllMeetings(meetings1)); // true

        var meetings2 = new List<Meeting> {
            new Meeting { Start = 9, End = 11 },
            new Meeting { Start = 10, End = 12 }
        };
        Console.WriteLine(CanAttendAllMeetings(meetings2)); // false
    }
}
