using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblStaffDetail_TransanctionRepository : BaseRepository<tblStaffDetail_Transanction>, ItblStaffDetail_TransanctionRepository
{
 public tblStaffDetail_TransanctionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
