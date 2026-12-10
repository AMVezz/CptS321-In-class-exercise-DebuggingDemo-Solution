using System;

namespace QuizAverage;

/// <summary>
/// Console entry point: averages a sample set of quiz scores and prints the result.
/// </summary>
internal static class Program
{
    private static void Main()
    {
        // Sample scores from the exercise. Their sum is 371, and 371 / 4 = 92.75,
        // so a correct program must print a fractional average here.
        int[] quizScores = { 80, 91, 100, 100 };
        decimal average = QuizCalculator.CalculateAverage(quizScores);

        Console.WriteLine($"Quiz scores: {string.Join(", ", quizScores)}");

        // "0.##" prints up to two decimal places and drops trailing zeros,
        // so 92.75 prints as "92.75" and 90 prints as "90".
        // Before the fix this line printed "Average: 92".
        Console.WriteLine($"Average: {average:0.##}");
    }
}
