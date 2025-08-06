public class Level
{
    public float completionTime;
    public bool isAvailble;

    public Level(float completionTime, bool isAvailble)
    {
        this.completionTime = completionTime;
        this.isAvailble = isAvailble;
    }
}