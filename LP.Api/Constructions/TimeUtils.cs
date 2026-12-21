namespace LP;

public static class TimeUtils {
    public static (int timesToExecute, long leftOverTimeInMs) CalculateTimesToExecuteCount(this long timeInMs, long timeForOneExecution) {
        return ((int) (timeInMs / timeForOneExecution), timeInMs % timeForOneExecution);
    }

    public static (ICollection<int> timesToExecute, long leftOverTimeInMs) CalculateTimesToExecute(this long timeInMs, long timeForOneExecution) {
        var (timesToExecute, leftOverTimeInMs) = timeInMs.CalculateTimesToExecuteCount(timeForOneExecution);
        var result = new List<int>();
        for (var i = 0; i < timesToExecute; i++) {
            result.Add((int) ((i + 1) * timeForOneExecution));
        }

        return (result, leftOverTimeInMs);
    }
}