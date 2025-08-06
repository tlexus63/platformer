public class BossStages
{
    public int CountBullets {  get; set; }
    public float ShootDelay {  get; set; }

    public BossStages(int CountBullets, float ShootDelay) { 
        this.CountBullets = CountBullets;
        this.ShootDelay = ShootDelay;
    }
}
