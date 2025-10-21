using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblDepartmentRepository : BaseRepository<tblDepartment>, ItblDepartmentRepository
{
 public tblDepartmentRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
