using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblDistrictWiseTrainingReportRepository : BaseRepository<tblDistrictWiseTrainingReport>, ItblDistrictWiseTrainingReportRepository
{
 public tblDistrictWiseTrainingReportRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
