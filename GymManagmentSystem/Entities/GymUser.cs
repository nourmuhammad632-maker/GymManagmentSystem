using GymManagmentSystem.Entities.Enums;

namespace GymManagmentSystem.Entities
{
    public abstract class GymUser:BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; }= default!;
        public string Phone { get; set; } = default!;
        public DateOnly DateOfBith {  get; set; }
        public Gender Gender { get; set; }
        public Address Adress { get; set; } = default!;
    }
}
