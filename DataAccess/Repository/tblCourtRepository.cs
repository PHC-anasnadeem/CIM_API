using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCourtRepository : BaseRepository<tblCourt>, ItblCourtRepository
{
 public tblCourtRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
