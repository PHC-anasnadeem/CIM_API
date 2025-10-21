using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class cmpt_ref_statusRepository : BaseRepository<cmpt_ref_status>, Icmpt_ref_statusRepository
{
 public cmpt_ref_statusRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
