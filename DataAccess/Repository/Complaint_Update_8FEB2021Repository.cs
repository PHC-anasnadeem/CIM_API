using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class Complaint_Update_8FEB2021Repository : BaseRepository<Complaint_Update_8FEB2021>, IComplaint_Update_8FEB2021Repository
{
 public Complaint_Update_8FEB2021Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
