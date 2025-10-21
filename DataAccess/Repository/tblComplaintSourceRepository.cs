using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaintSourceRepository : BaseRepository<tblComplaintSource>, ItblComplaintSourceRepository
{
 public tblComplaintSourceRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
