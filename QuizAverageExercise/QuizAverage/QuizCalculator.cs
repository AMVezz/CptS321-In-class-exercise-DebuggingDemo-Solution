using System;

namespace QuizAverage;

/// <summary>
/// Calculates statistics for a set of quiz scores.
/// </summary>
public static class QuizCalculator
{
    /// <summary>
    /// Returns the average of the given quiz scores, keeping the fractional part
    /// (for example, 80, 91, 100, 100 averages to 92.75, not 92).
    /// </summary>
    /// <param name="quizScores">The quiz scores to average. Must contain at least one score.</param>
    /// <returns>The exact average as a decimal.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="quizScores"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="quizScores"/> is empty.</exception>
    public static decimal CalculateAverage(int[] quizScores)
    {
        // Reject missing or empty input up front; an empty array would
        // otherwise cause a divide-by-zero below.
        ArgumentNullException.ThrowIfNull(quizScores);
        if (quizScores.Length == 0)
        {
            throw new ArgumentException("Enter at least one quiz score.", nameof(quizScores));
        }

        // Add up every score. Scores are whole numbers, so an int total is fine.
        int total = 0;
        foreach (int score in quizScores)
        {
            total += score;
        }

        int numberOfScores = quizScores.Length;

        // THE BUG (original code): decimal average = total / numberOfScores;
        // Both operands are ints, so C# performs integer division first and
        // throws away the remainder (371 / 4 == 92). Only then is the already
        // truncated result converted to decimal, so the ".75" is lost.
        //
        // THE FIX: cast one operand to decimal BEFORE dividing. That makes C#
        // use decimal division, which keeps the fractional part (371 / 4 == 92.75).
        decimal average = (decimal)total / numberOfScores;
        return average;
    }
}
