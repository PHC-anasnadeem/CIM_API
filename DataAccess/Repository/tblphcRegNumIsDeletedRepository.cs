using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblphcRegNumIsDeletedRepository : BaseRepository<tblphcRegNumIsDeleted>, ItblphcRegNumIsDeletedRepository
{
 public tblphcRegNumIsDeletedRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
