using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLicenseCOODashboard_OLDRepository : BaseRepository<tblLicenseCOODashboard_OLD>, ItblLicenseCOODashboard_OLDRepository
{
 public tblLicenseCOODashboard_OLDRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
