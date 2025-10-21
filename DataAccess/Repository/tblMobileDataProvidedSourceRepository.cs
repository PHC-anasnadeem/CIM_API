using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileDataProvidedSourceRepository : BaseRepository<tblMobileDataProvidedSource>, ItblMobileDataProvidedSourceRepository
{
 public tblMobileDataProvidedSourceRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
