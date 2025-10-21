using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblOrgTypeRepository : BaseRepository<tblOrgType>, ItblOrgTypeRepository
{
 public tblOrgTypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
