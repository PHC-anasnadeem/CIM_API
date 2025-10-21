using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLegalDisposalNatureRepository : BaseRepository<tblLegalDisposalNature>, ItblLegalDisposalNatureRepository
{
 public tblLegalDisposalNatureRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
