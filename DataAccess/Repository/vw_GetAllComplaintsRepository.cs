using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllComplaintsRepository : BaseRepository<vw_GetAllComplaints>, Ivw_GetAllComplaintsRepository
{
 public vw_GetAllComplaintsRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
