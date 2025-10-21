using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblphcRegNumNotDeletedRepository : BaseRepository<tblphcRegNumNotDeleted>, ItblphcRegNumNotDeletedRepository
{
 public tblphcRegNumNotDeletedRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
