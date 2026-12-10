# CptS 321 Debugging Exercise — Solution

Solution for the [Quiz Average Calculator exercise](https://github.com/anthonyalperov/CptS321-In-class-excercise-DebuggingDemo).
The bug is fixed in `QuizAverage/QuizCalculator.cs`, and the tests in `QuizAverage.Tests` cover the original input, the smallest failing input, and a whole-number average.

## 1. Observe the failure

Run the starter app with the sample scores `[80, 91, 100, 100]`:

```
Quiz scores: 80, 91, 100, 100
Average: 92
```

By hand: 80 + 91 + 100 + 100 = 371, and 371 / 4 = **92.75**. The app drops the `.75`.

## 2. Form a hypothesis and shrink the input

**Hypothesis:** the average is computed with integer division, so any remainder is thrown away before the value becomes a `decimal`.

**Prediction:** if this is true, the bug appears whenever the total does not divide evenly by the number of scores, and never when it does.

Shrink the failing input by removing scores one at a time and keeping any smaller input that still fails:

| Scores | Expected | Buggy result | Still fails? |
|---|---|---|---|
| 80, 91, 100, 100 | 92.75 | 92 | yes |
| 80, 91, 100 | 90.33 | 90 | yes |
| 80, 91 | 85.5 | 85 | yes |
| 80 | 80 | 80 | no |
| 80, 100 | 90 | 90 | no |

`[80, 91]` is the smallest failing input. A single score can never fail (x / 1 has no remainder), and `[80, 100]` passes because 180 divides evenly by 2. That matches the prediction: only an uneven division fails.

## 3. Confirm with the debugger

Set a breakpoint on the average line in `QuizCalculator.CalculateAverage` and run with the debugger (Visual Studio: **F5**; Rider: the bug icon).

When execution pauses there, check the values:

- **Visual Studio:** Locals or Watch window
- **Rider:** Threads & Variables tab (or the inline values in the editor)

You'll see `total = 371` and `numberOfScores = 4`, both `int`. Step over the line and `average` becomes `92`, not `92.75`. The division happened in `int` before the result was stored as a `decimal`, which confirms the hypothesis.

## 4. Fix

```csharp
// Before: int / int → integer division, remainder lost (371 / 4 == 92)
decimal average = total / numberOfScores;

// After: decimal / int → decimal division, remainder kept (371 / 4 == 92.75)
decimal average = (decimal)total / numberOfScores;
```

Casting one operand to `decimal` before dividing makes C# use decimal division.

## 5. Verify

```bash
cd QuizAverageExercise
dotnet run --project QuizAverage
dotnet test
```

Expected output:

```
Quiz scores: 80, 91, 100, 100
Average: 92.75
```

and all three tests pass:

| Test | Input | Expected |
|---|---|---|
| `CalculateAverage_KeepsFractionalPart` | 80, 91, 100, 100 | 92.75 |
| `CalculateAverage_MinimalFailingInput` | 80, 91 | 85.5 |
| `CalculateAverage_ReturnsWholeNumberAverage` | 80, 100 | 90 |

Requires the .NET 10 SDK.

## Lecture demo: CartDebugDemo

`CartDebugDemo/` is the shopping-cart program used in the lecture slides (delta debugging and the Visual Studio and Rider walkthroughs). It keeps its bug on purpose: `CalculateLineTotal` returns `unitPrice` and ignores `quantity`, so carts with more than one of an item come out low.

```
cd CartDebugDemo
dotnet run
```

To follow the IDE slides, open `CartDebugDemo.sln`, set a breakpoint on line 14 (`RunExample("Reduced cart", ...)`), start debugging, and step into `CalculateLineTotal`.
