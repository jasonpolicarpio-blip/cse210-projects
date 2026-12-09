using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        Running running = new Running(new DateTime(2026, 11, 3), 30, 3.0);
        activities.Add(running);

        Cycling cycling = new Cycling(new DateTime(2026, 11, 3), 45, 12.0);
        activities.Add(cycling);

        Swimming swimming = new Swimming(new DateTime(2026, 11, 3), 60, 40);
        activities.Add(swimming);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}