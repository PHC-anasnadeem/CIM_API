using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLegalDirectionRepository : BaseRepository<tblLegalDirection>, ItblLegalDirectionRepository
{
 public tblLegalDirectionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
