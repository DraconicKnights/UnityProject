namespace Interfaces
{
    public interface IEnemy
    {
        public string Name { get; set; }
        public float Health { get; set; }
        public int ID { get; set; }

        void Damage();
    }
}