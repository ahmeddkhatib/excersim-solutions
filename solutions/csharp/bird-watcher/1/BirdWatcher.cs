class BirdCount
{
    private int[] birdsPerDay;

    public BirdCount(int[] birdsPerDay)
    {
        this.birdsPerDay = birdsPerDay;
    }

    public static int[] LastWeek() => new int[] {0, 2, 5, 3, 7, 8, 4};

    public int Today() => birdsPerDay[birdsPerDay.Length - 1];

    public void IncrementTodaysCount()
    {
        birdsPerDay[birdsPerDay.Length - 1] += 1;
    }

    public bool HasDayWithoutBirds() => birdsPerDay.Contains(0);

    public int CountForFirstDays(int numberOfDays)
    {
        int total = 0;
        
        for (var i = 0; i < numberOfDays; i++){
            total += birdsPerDay[i];
        }
        
        return total;
    }

    public int BusyDays()
    {
        int busyDay = 0;

        foreach (var bird in birdsPerDay)
        {
            if (bird >= 5){
                busyDay += 1;
            }
        }

        return busyDay;
    }
}
