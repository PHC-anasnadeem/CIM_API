using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class ExecutiveManagementRepository : BaseRepository<ExecutiveManagement>, IExecutiveManagementRepository
{
 public ExecutiveManagementRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
