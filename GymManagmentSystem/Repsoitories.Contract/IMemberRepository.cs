using GymManagmentSystem.Entities;
using GymManagmentSystem.ViewModels.MemberViewModels;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repsoitories.Contract
{
    public interface IMemberRepository  

    { // make repository ==> deal with db

        //get all members ,return i enumerable of member from db 
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);

        // get specific member with his id , and using nullable because possibility of not existing the member
        Task<Member?> GetMemberByIdWithCurrentOrUpComingMemberShipAsync(int id,DateTime now, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<Member, bool>>predicate, CancellationToken ct = default);
        Task<int> AddAsync(Member member,CancellationToken ct = default);


        Task<Member?> FirstOrDefault(Expression<Func<Member, bool>> predicate,bool tracking=false,CancellationToken ct =default);
        Task<int> UpdateMembersAsync(CancellationToken ct = default);
        Task<int>DeleteMemberAsync(Member member,CancellationToken ct =default);
    
    }
}
