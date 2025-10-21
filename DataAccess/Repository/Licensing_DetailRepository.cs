using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class Licensing_DetailRepository : BaseRepository<Licensing_Detail>, ILicensing_DetailRepository
{
 public Licensing_DetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
