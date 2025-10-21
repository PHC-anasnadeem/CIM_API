using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblFileEnteredStatuRepository : BaseRepository<tblFileEnteredStatu>, ItblFileEnteredStatuRepository
{
 public tblFileEnteredStatuRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
