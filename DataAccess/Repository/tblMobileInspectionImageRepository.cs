using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileInspectionImageRepository : BaseRepository<tblMobileInspectionImage>, ItblMobileInspectionImageRepository
{
 public tblMobileInspectionImageRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
