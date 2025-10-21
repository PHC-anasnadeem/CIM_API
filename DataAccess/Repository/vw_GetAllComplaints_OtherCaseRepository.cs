using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllComplaints_OtherCaseRepository : BaseRepository<vw_GetAllComplaints_OtherCase>, Ivw_GetAllComplaints_OtherCaseRepository
{
 public vw_GetAllComplaints_OtherCaseRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
