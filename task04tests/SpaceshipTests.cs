using Xunit;

public class SpaceshipTests
{
    [Fact]
    public void Cruiser_ShouldHaveCorrectStats()
    {
        ISpaceship cruiser = new Cruiser();
        Assert.Equal(50, cruiser.Speed);
        Assert.Equal(100, cruiser.FirePower);
    }

    [Fact]
    public void Fighter_ShouldHaveCorrectStats()
    {
        ISpaceship fighter = new Fighter();
        Assert.Equal(100, fighter.Speed);
        Assert.Equal(50, fighter.FirePower);
    }

    [Fact]
    public void Fighter_ShouldBeFasterThanCruiser()
    {
        var fighter = new Fighter();
        var cruiser = new Cruiser();
        Assert.True(fighter.Speed > cruiser.Speed);
    }

    [Fact]
    public void Cruiser_ShouldHaveMoreFirePowerThanFighter()
    {
        var cruiser = new Cruiser();
        var fighter = new Fighter();
        Assert.True(cruiser.FirePower > fighter.FirePower);
    }

    [Fact]
    public void Cruiser_MoveForward_ChangesWay()
    {
        var cruiser = new Cruiser();
        Assert.Equal(0, cruiser.GetWay());
        cruiser.MoveForward();
        cruiser.MoveForward();
        Assert.Equal(100, cruiser.GetWay());
    }
    [Fact]
    public void Fighter_MoveForward_ChangesWay()
    {
        var fighter = new Fighter();
        Assert.Equal(0, fighter.GetWay());
        fighter.MoveForward();
        fighter.MoveForward();
        fighter.MoveForward();
        Assert.Equal(300, fighter.GetWay());
    }

    [Fact]
    public void Rotate_ChangesAngle()
    {
        var fighter = new Fighter(); 
        Assert.Equal(0, fighter.GetAngle());
        fighter.Rotate(90);
        Assert.Equal(90, fighter.GetAngle());
        fighter.Rotate(50);
        Assert.Equal(140, fighter.GetAngle());
    }

    [Fact]
    public void Rotate360_ReturnsToZero()
    {
        var cruiser = new Cruiser();
        cruiser.Rotate(360);
        Assert.Equal(0, cruiser.GetAngle());
    }

    [Fact]
    public void Rotate_NegativeAnglе()
    {
        var fighter = new Fighter(); 
        fighter.Rotate(-90);
        Assert.Equal(270, fighter.GetAngle());
        fighter.Rotate(-180);
        Assert.Equal(90, fighter.GetAngle());
    }

    [Fact]
    public void Cruiser_Fire_ChangesNumberOfFire()
    {
        var cruiser = new Cruiser();
        Assert.Equal(0, cruiser.GetNumberOfFire());
        cruiser.Fire();
        cruiser.Fire();
        cruiser.Fire();
        Assert.Equal(300, cruiser.GetNumberOfFire());
    }

    [Fact]
    public void Fighter_Fire_ChangesNumberOfFire()
    {
        var fighter = new Fighter();
        Assert.Equal(0, fighter.GetNumberOfFire());
        fighter.Fire();
        fighter.Fire();
        fighter.Fire();
        Assert.Equal(150, fighter.GetNumberOfFire()); 
    }
}