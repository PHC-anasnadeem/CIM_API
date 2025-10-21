using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileImageRepository : BaseRepository<tblMobileImage>, ItblMobileImageRepository
{
 public tblMobileImageRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
