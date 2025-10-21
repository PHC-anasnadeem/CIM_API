using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblAQCFineCollectionRepository : BaseRepository<tblAQCFineCollection>, ItblAQCFineCollectionRepository
{
 public tblAQCFineCollectionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
