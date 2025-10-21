using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileDistanceRepository : BaseRepository<tblMobileDistance>, ItblMobileDistanceRepository
{
 public tblMobileDistanceRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
