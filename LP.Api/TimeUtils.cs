namespace LP;

public static class TimeUtils {
    public static (int timesToExecute, long leftOverTimeInMs) CalculateTimesToExecute(this long timeInMs, long timeForOneExecution) {
        return ((int) (timeInMs / timeForOneExecution), timeInMs % timeForOneExecution);
    }
}