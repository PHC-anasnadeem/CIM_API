using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTenderRepository : BaseRepository<tblTender>, ItblTenderRepository
{
 public tblTenderRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
