using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblFineDiscountedByRepository : BaseRepository<tblFineDiscountedBy>, ItblFineDiscountedByRepository
{
 public tblFineDiscountedByRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
