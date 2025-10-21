using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileCurrentStatuRepository : BaseRepository<tblMobileCurrentStatu>, ItblMobileCurrentStatuRepository
{
 public tblMobileCurrentStatuRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
