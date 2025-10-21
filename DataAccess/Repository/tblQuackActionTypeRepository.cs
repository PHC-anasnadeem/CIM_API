using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblQuackActionTypeRepository : BaseRepository<tblQuackActionType>, ItblQuackActionTypeRepository
{
 public tblQuackActionTypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
