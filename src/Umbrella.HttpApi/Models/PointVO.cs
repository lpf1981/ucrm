namespace Umbrella.Models
{
    public class PointVO
    {
        public string secretKey {get; set; }
        public int x { get; set; }
        public int y { get; set; }

        public PointVO(int x, int y, string secretKey)
        {
            this.secretKey = secretKey;
            this.x = x;
            this.y = y;
        }

        public PointVO()
        {
        }

        public PointVO(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }
}
