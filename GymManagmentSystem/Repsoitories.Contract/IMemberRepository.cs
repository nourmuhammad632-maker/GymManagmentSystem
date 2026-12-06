using GymManagmentSystem.Entities;

namespace GymManagmentSystem.Repsoitories.Contract
{
    public interface IMemberRepository  

    { // make repository ==> deal with db

        //get all members ,return i enumerable of member from db 
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);

        // get specific member with his id , and using nullable because possibility of not existing the member
        Task<Member?> GetMemberByIdWithCurrentOrUpComingMemberShipAsync(int id,DateTime now, CancellationToken ct = default);

    }
}
