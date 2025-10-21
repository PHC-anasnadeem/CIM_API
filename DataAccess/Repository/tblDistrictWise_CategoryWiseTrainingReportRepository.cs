using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblDistrictWise_CategoryWiseTrainingReportRepository : BaseRepository<tblDistrictWise_CategoryWiseTrainingReport>, ItblDistrictWise_CategoryWiseTrainingReportRepository
{
 public tblDistrictWise_CategoryWiseTrainingReportRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
