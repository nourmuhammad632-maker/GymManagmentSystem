namespace GymManagmentSystem.Entities
{
    public class Session:BaseEntity
    {
        public string Describtion { get; set; }
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }


        public Trainer Trainer { get; set; } = default!;
        public int TrainerId { get; set; }

    }
}
