using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblFileUpload_Error_AnalysisRepository : BaseRepository<tblFileUpload_Error_Analysis>, ItblFileUpload_Error_AnalysisRepository
{
 public tblFileUpload_Error_AnalysisRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
