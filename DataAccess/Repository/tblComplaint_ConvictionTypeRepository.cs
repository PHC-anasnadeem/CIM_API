using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaint_ConvictionTypeRepository : BaseRepository<tblComplaint_ConvictionType>, ItblComplaint_ConvictionTypeRepository
{
 public tblComplaint_ConvictionTypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
