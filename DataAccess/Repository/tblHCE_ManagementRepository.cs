using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCE_ManagementRepository : BaseRepository<tblHCE_Management>, ItblHCE_ManagementRepository
{
 public tblHCE_ManagementRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
