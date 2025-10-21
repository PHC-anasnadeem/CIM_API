using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblOrg_TypeRepository : BaseRepository<tblOrg_Type>, ItblOrg_TypeRepository
{
 public tblOrg_TypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
