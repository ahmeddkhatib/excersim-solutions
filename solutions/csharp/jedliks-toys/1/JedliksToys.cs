class RemoteControlCar
{
    private int _distance = 0;

    private int _batPerct = 100;
    
    public static RemoteControlCar Buy() => new RemoteControlCar();

    public string DistanceDisplay() => $"Driven {_distance} meters";

    public string BatteryDisplay() {
        if (_batPerct == 0) {
            return "Battery empty";
        }
        return $"Battery at {_batPerct}%";
    }

    public void Drive()
    {
        if (_batPerct == 0) {
            return;
        }
        _distance += 20;
        _batPerct -= 1;   
    }
}
