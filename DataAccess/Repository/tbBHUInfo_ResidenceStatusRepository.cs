using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tbBHUInfo_ResidenceStatusRepository : BaseRepository<tbBHUInfo_ResidenceStatus>, ItbBHUInfo_ResidenceStatusRepository
{
 public tbBHUInfo_ResidenceStatusRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
