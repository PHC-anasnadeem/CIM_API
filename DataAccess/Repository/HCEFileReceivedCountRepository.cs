using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class HCEFileReceivedCountRepository : BaseRepository<HCEFileReceivedCount>, IHCEFileReceivedCountRepository
{
 public HCEFileReceivedCountRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
