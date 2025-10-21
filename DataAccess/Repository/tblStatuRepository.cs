using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblStatuRepository : BaseRepository<tblStatu>, ItblStatuRepository
{
 public tblStatuRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
