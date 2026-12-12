using GymManagmentSystem.Entities;
using GymManagmentSystem.ViewModels.MemberViewModels;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repsoitories.Contract
{
    public interface IMemberRepository:IGenericRepository<Member>

    {
        // make repository ==> deal with db
        #region before generric


        ////get all members ,return i enumerable of member from db 
        //Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);

        // get specific member with his id , and using nullable because possibility of not existing the member


        //Task<bool> AnyAsync(Expression<Func<Member, bool>>predicate, CancellationToken ct = default);
        //Task<int> AddAsync(Member member,CancellationToken ct = default);


        //Task<Member?> FirstOrDefault(Expression<Func<Member, bool>> predicate,bool tracking=false,CancellationToken ct =default);
        //Task<int> UpdateMembersAsync(CancellationToken ct = default);
        //Task<int>DeleteMemberAsync(Member member,CancellationToken ct =default);


        #endregion

        Task<Member?> GetMemberByIdWithCurrentOrUpComingMemberShipAsync(int id, DateTime now, CancellationToken ct = default);


    }
}
