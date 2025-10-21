using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblStaffDetailRepository : BaseRepository<tblStaffDetail>, ItblStaffDetailRepository
{
 public tblStaffDetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
