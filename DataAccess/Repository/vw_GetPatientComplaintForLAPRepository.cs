using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetPatientComplaintForLAPRepository : BaseRepository<vw_GetPatientComplaintForLAP>, Ivw_GetPatientComplaintForLAPRepository
{
 public vw_GetPatientComplaintForLAPRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
