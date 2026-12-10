class RemoteControlCar
{
    private readonly int _speed;
    private readonly int _batteryDrain;
    private int _distanceDrove;
    private int _batteryPerct = 100;
    
    public RemoteControlCar (int speed, int batteryDrain) {
        _speed = speed;
        _batteryDrain = batteryDrain;
    }

    public bool BatteryDrained() => (_batteryPerct < _batteryDrain);

    public int DistanceDriven() => _distanceDrove;

    public void Drive()
    {
        if (!BatteryDrained()){
            _distanceDrove += _speed;
            _batteryPerct -= _batteryDrain;   
        }
    }

    public static RemoteControlCar Nitro() => new RemoteControlCar(50, 4);
}

class RaceTrack
{
    private readonly int _distance;

    public RaceTrack (int distance) {
        _distance = distance;
    }

    public bool TryFinishTrack(RemoteControlCar car)
    {
       while ((car.DistanceDriven() < _distance) && (!car.BatteryDrained())) {
            car.Drive();
       }
        return car.DistanceDriven() >= _distance;
    }
}
