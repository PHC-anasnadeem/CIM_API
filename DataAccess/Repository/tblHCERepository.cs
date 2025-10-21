using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCERepository : BaseRepository<tblHCE>, ItblHCERepository
{
 public tblHCERepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
