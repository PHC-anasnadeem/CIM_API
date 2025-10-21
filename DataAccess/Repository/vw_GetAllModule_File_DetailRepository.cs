using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllModule_File_DetailRepository : BaseRepository<vw_GetAllModule_File_Detail>, Ivw_GetAllModule_File_DetailRepository
{
 public vw_GetAllModule_File_DetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
