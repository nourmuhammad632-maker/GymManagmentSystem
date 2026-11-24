using GymManagmentSystem.Entities.Enums;

namespace GymManagmentSystem.Entities
{
    public class Trainer:GymUser
    {
        public  DateTime HireDate { get; set; }
        public Specialites Specialites { get; set; }


        public ICollection<Session> Sessions { get; set; } = default!;


    }
}
