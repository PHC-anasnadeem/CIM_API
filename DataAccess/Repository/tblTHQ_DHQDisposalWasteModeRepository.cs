using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTHQ_DHQDisposalWasteModeRepository : BaseRepository<tblTHQ_DHQDisposalWasteMode>, ItblTHQ_DHQDisposalWasteModeRepository
{
 public tblTHQ_DHQDisposalWasteModeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
