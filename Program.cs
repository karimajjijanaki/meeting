using System;
using System.Collections.Generic;

public class Meeting
{
    public int Start { get; set; }
    public int End { get; set; }
}

public class Program
{
    public static bool CanAttendAllMeetings(List<Meeting> meetings)
    {
        if (meetings == null || meetings.Count <= 1)
            return true;

        // Sort by start time
        meetings.Sort((a, b) => a.Start.CompareTo(b.Start));

        for (int i = 0; i < meetings.Count - 1; i++)
        {
            if (meetings[i].End > meetings[i + 1].Start)
                return false;
        }

        return true;
    }

    public static void Main(string[] args)
    {
        // Test case 1: No overlaps
        var meetings1 = new List<Meeting> {
            new Meeting { Start = 9, End = 10 },
            new Meeting { Start = 10, End = 11 },
            new Meeting { Start = 11, End = 12 }
        };
        Console.WriteLine("Test 1 (no overlaps): " + CanAttendAllMeetings(meetings1)); // Expected: true

        // Test case 2: Overlaps
        var meetings2 = new List<Meeting> {
            new Meeting { Start = 9, End = 11 },
            new Meeting { Start = 10, End = 12 }
        };
        Console.WriteLine("Test 2 (overlaps): " + CanAttendAllMeetings(meetings2)); // Expected: false

        // Test case 3: Empty list
        var meetings3 = new List<Meeting>();
        Console.WriteLine("Test 3 (empty list): " + CanAttendAllMeetings(meetings3)); // Expected: true

        // Test case 4: Single meeting
        var meetings4 = new List<Meeting> { new Meeting { Start = 9, End = 10 } };
        Console.WriteLine("Test 4 (single meeting): " + CanAttendAllMeetings(meetings4)); // Expected: true

        // Test case 5: Overlaps with multiple
        var meetings5 = new List<Meeting> {
            new Meeting { Start = 1, End = 3 },
            new Meeting { Start = 2, End = 4 },
            new Meeting { Start = 3, End = 5 }
        };
        Console.WriteLine("Test 5 (overlaps multiple): " + CanAttendAllMeetings(meetings5)); // Expected: false

        
    }
}
