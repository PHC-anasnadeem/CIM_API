using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaint_ConvictionTypeDetailRepository : BaseRepository<tblComplaint_ConvictionTypeDetail>, ItblComplaint_ConvictionTypeDetailRepository
{
 public tblComplaint_ConvictionTypeDetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
