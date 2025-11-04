using System.Collections.Generic;
using System.Reflection;
using System.Xml.XPath;


/*
 * Appendix for COMP309 Assignment 1 - Activity Selection Problem
 * Luke Wood
 * 201232312
 * Sglwood4@liverpool.ac.uk
 */
List<Tuple<int, int>> activities = new List<Tuple<int, int>>();
int maxTime, maxActivities, startActivities, startTime;
maxTime = 0;
maxActivities = 0;
startTime = 1;
startActivities = 0;
int maxtries = 100000;

//no input checing to save time
Console.WriteLine("Please enter the max number of activities");
maxActivities = int.Parse(Console.ReadLine());
Console.WriteLine("Please enter the max amount of time;");
maxTime = int.Parse(Console.ReadLine());
Console.WriteLine("Please enter the starting number of activities");
startActivities = int.Parse(Console.ReadLine());
Console.WriteLine("Please enter the starting amount of time");
startTime = int.Parse(Console.ReadLine());
Console.WriteLine("Please enter the max number of random generations per iteration");
maxtries = int.Parse(Console.ReadLine());
performBruteForce();
/*
 * Uses greedy to find optimum activities that are compatible. Takes list of activities. Returns optimum number of activities.
 */
int calcOptimumAnswer(List<Tuple<int,int>> acts, int activityCount = 0) 
{
    if (acts.Count == 0) return activityCount;
    var orderedByFinish = acts.OrderBy(t => t.Item2).ToList();
    var first = new Tuple<int,int>(orderedByFinish[0].Item1,orderedByFinish[0].Item2);
    orderedByFinish.RemoveAt(0);

    var remaining = orderedByFinish
      .Where(a => a.Item1 >= first.Item2)
      .ToList();
    
    return calcOptimumAnswer(remaining, activityCount + 1); 
}
/*
 * Calculates a solution whereby the algorithm recrsively selects the activity with the fewest overlaps. Returns a list of the selected activities' start and finish times
 */
List<Tuple<int,int>> calcFewestOverlapsAnswer(List<Tuple<int, int>> acts, List<Tuple<int, int>> chosenActivities)
{

    // Base case: if no activities remain, return what we’ve chosen
    if (acts.Count == 0)
        return chosenActivities;

    // Find the activity with the fewest overlaps
    var overlapsResult = calcNumberOfOverlaps(acts);
    var overlaps = overlapsResult.Item1;
    var bestActivity = overlapsResult.Item2;

    // Add it to the chosen list
    chosenActivities.Add(bestActivity);

    // Filter out all overlapping activities (including the chosen one)
    var remaining = acts
        .Where(a => (a.Item2 <= bestActivity.Item1 || a.Item1 >= bestActivity.Item2) && a != bestActivity)
        .ToList();

    // Recurse on what’s left
    return calcFewestOverlapsAnswer(remaining, chosenActivities);
}

/*
 * Calculates overlaps, takes a list of s(A) and f(A). Returns the activity with the fewest overlaps along with elements that overlap with it.
 */
Tuple<List<Tuple<int,int>>,Tuple<int,int>> calcNumberOfOverlaps(List<Tuple<int, int>> acts)
{
    int currentMinimum = int.MaxValue;
    Tuple<int, int> bestActivity = acts[0];
    List<Tuple<int,int>> bestActivityOverlaps = new List<Tuple<int,int>>();
    foreach (var activity in acts)
    {
        // Find all activities that overlap with this one
        var overlaps = acts
            .Where(a => !(a.Item2 <= activity.Item1 || a.Item1 >= activity.Item2) && a != activity)
            .ToList();

        if (overlaps.Count < currentMinimum)
        {
            currentMinimum = overlaps.Count;
            bestActivity = activity;
            bestActivityOverlaps = overlaps;
        }
    }   
    return new Tuple<List<Tuple<int, int>>, Tuple<int, int>>(bestActivityOverlaps, bestActivity);
}
/*
 * Performs random brute force to find an instance where Algorithm B fails, contrained by the params set by the user on the CLI.
 */
 bool performBruteForce()
{

    //loops for every possible number of activities starting with the first
    for (int iTime = startTime; iTime <= maxTime; iTime++)
    {
        Console.WriteLine($"Working for {iTime} max time");
        for (int index = startActivities; index <= maxActivities; index++)
        {
            Console.WriteLine($"Working for {index} number of activities");
            //loops for maxtries number of random positions for the activities
            for (int index2 = 0; index2 < maxtries; index2++)
            {
                int remainder;
                Math.DivRem(index2, 1000000, out remainder);
                if (remainder == 0)
                {
                    Console.WriteLine($"Working on iteration {index2}");
                }
                activities.Clear();
                for (int activityIndex = 0; activityIndex < index; activityIndex++)
                {
                    int start = Random.Shared.Next(0, iTime - 1);
                    int length = Random.Shared.Next(1, iTime - start);
                    int finish = start + length;
                    activities.Add(new Tuple<int, int>(start, finish));

                }

                int optimum = calcOptimumAnswer(new List<Tuple<int, int>>(activities));
                var subOptimum = calcFewestOverlapsAnswer(new List<Tuple<int, int>>(activities), new List<Tuple<int, int>>());
                if (subOptimum.Count < optimum)
                {
                    Console.WriteLine("We have found an answer");
                    Console.WriteLine("Trace: List of generated activities: ");
                    foreach (var act in activities)
                    {
                        Console.WriteLine($"Activity: Start {act.Item1}, Finish {act.Item2}");
                    }
                    return true;
                }
                if (subOptimum.Count > optimum)
                {
                    Console.WriteLine("Error: Suboptimal solution is greater than optimal solution, there is a problem with the algorithm");
                    return false;
                }
            }
        }
    }
    Console.WriteLine("No answer found");

    return false;
}

