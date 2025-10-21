using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblDistrict_PunjabRepository : BaseRepository<tblDistrict_Punjab>, ItblDistrict_PunjabRepository
{
 public tblDistrict_PunjabRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
