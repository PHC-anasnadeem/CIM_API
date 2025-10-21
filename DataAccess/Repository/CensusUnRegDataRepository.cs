using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class CensusUnRegDataRepository : BaseRepository<CensusUnRegData>, ICensusUnRegDataRepository
{
 public CensusUnRegDataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
