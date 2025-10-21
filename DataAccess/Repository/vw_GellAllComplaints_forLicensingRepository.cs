using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GellAllComplaints_forLicensingRepository : BaseRepository<vw_GellAllComplaints_forLicensing>, Ivw_GellAllComplaints_forLicensingRepository
{
 public vw_GellAllComplaints_forLicensingRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
