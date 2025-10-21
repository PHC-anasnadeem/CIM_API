using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class CompleteCensusDataRepository : BaseRepository<CompleteCensusData>, ICompleteCensusDataRepository
{
 public CompleteCensusDataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
