using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblPhcRegistration_MachineryRepository : BaseRepository<tblPhcRegistration_Machinery>, ItblPhcRegistration_MachineryRepository
{
 public tblPhcRegistration_MachineryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
