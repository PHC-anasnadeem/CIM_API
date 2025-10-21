using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblPayment_DetailRepository : BaseRepository<tblPayment_Detail>, ItblPayment_DetailRepository
{
 public tblPayment_DetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
