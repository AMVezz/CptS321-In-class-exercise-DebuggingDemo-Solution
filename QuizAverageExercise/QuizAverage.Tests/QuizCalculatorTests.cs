using NUnit.Framework;
using QuizAverage;

namespace QuizAverage.Tests;

/// <summary>
/// Tests for <see cref="QuizCalculator.CalculateAverage"/>. Together they cover the
/// three inputs the exercise asks you to verify the fix with: the original failing
/// scores, the smallest failing input, and a whole-number average.
/// </summary>
public class QuizCalculatorTests
{
    // Whole-number average: 180 / 2 = 90 exactly. This test passed even with the
    // bug, because integer division has nothing to drop. That is why the bug was
    // easy to miss: it only shows up when the sum doesn't divide evenly.
    [Test]
    public void CalculateAverage_ReturnsWholeNumberAverage()
    {
        int[] scores = { 80, 100 };

        decimal average = QuizCalculator.CalculateAverage(scores);

        Assert.That(average, Is.EqualTo(90m));
    }

    // Original failing input from the exercise: 371 / 4 = 92.75.
    // Before the fix this returned 92.
    [Test]
    public void CalculateAverage_KeepsFractionalPart()
    {
        int[] scores = { 80, 91, 100, 100 };

        decimal average = QuizCalculator.CalculateAverage(scores);

        Assert.That(average, Is.EqualTo(92.75m));
    }

    // Smallest failing input, found by removing scores one at a time while the
    // failure still reproduced (delta debugging). A single score can never fail
    // (x / 1 has no remainder), so two scores with an odd sum is the minimum:
    // 171 / 2 = 85.5. Before the fix this returned 85.
    [Test]
    public void CalculateAverage_MinimalFailingInput()
    {
        int[] scores = { 80, 91 };

        decimal average = QuizCalculator.CalculateAverage(scores);

        Assert.That(average, Is.EqualTo(85.5m));
    }
}
