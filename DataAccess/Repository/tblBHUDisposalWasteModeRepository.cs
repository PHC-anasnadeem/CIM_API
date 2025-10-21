using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBHUDisposalWasteModeRepository : BaseRepository<tblBHUDisposalWasteMode>, ItblBHUDisposalWasteModeRepository
{
 public tblBHUDisposalWasteModeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
