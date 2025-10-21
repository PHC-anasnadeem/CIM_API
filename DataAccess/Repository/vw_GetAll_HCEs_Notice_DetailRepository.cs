using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAll_HCEs_Notice_DetailRepository : BaseRepository<vw_GetAll_HCEs_Notice_Detail>, Ivw_GetAll_HCEs_Notice_DetailRepository
{
 public vw_GetAll_HCEs_Notice_DetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
