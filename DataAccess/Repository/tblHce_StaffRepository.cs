using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHce_StaffRepository : BaseRepository<tblHce_Staff>, ItblHce_StaffRepository
{
 public tblHce_StaffRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
