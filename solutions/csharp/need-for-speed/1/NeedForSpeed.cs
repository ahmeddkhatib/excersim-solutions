class RemoteControlCar
{
    private int speed;
    private int batteryDrain;
    private int distanceDrove;
    private int batteryPerct = 100;
    
    public RemoteControlCar (int speed, int batteryDrain) {
        this.speed = speed;
        this.batteryDrain = batteryDrain;
    }

    public bool BatteryDrained() => (batteryPerct < batteryDrain);

    public int DistanceDriven() => distanceDrove;

    public void Drive()
    {
        if (batteryPerct >= batteryDrain){
            distanceDrove += speed;
            batteryPerct -= batteryDrain;   
        }
    }

    public static RemoteControlCar Nitro() => new RemoteControlCar(50, 4);
}

class RaceTrack
{
    private int distance;

    public RaceTrack (int distance) {
        this.distance = distance;
    }

    public bool TryFinishTrack(RemoteControlCar car)
    {
       while ((car.DistanceDriven() < distance) && (!car.BatteryDrained())) {
            car.Drive();
       }
        if (car.DistanceDriven() >= distance){
            return true;
        } else 
        {
            return false;
        }
    }
}
