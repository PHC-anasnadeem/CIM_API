using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAll_MSDS_Docs_Downloaded_CountRepository : BaseRepository<vw_GetAll_MSDS_Docs_Downloaded_Count>, Ivw_GetAll_MSDS_Docs_Downloaded_CountRepository
{
 public vw_GetAll_MSDS_Docs_Downloaded_CountRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
