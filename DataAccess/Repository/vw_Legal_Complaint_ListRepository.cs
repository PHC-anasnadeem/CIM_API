using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_Legal_Complaint_ListRepository : BaseRepository<vw_Legal_Complaint_List>, Ivw_Legal_Complaint_ListRepository
{
 public vw_Legal_Complaint_ListRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
