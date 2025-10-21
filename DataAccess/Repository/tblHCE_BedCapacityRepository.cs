using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCE_BedCapacityRepository : BaseRepository<tblHCE_BedCapacity>, ItblHCE_BedCapacityRepository
{
 public tblHCE_BedCapacityRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
