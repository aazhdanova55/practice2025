public class Cruiser : ISpaceship
{
    public int Speed => 50;
    public int FirePower => 100;
    private int _way = 0;
    private int _angle = 0;
    private int _numberOfFire = 0; 
    public void MoveForward()
    {
        _way += Speed;
    }
    public void Rotate(int angle)
    {
        _angle += angle;
        while (_angle >= 360) {_angle -= 360;}
        while (_angle < 0) {_angle += 360;}
    }
    public void Fire()
    {
        _numberOfFire += FirePower;
    }
    public int GetWay() => _way;
    public int GetAngle() => _angle;
    public int GetNumberOfFire() => _numberOfFire;
}