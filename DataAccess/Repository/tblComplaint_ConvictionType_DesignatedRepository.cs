using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaint_ConvictionType_DesignatedRepository : BaseRepository<tblComplaint_ConvictionType_Designated>, ItblComplaint_ConvictionType_DesignatedRepository
{
 public tblComplaint_ConvictionType_DesignatedRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
