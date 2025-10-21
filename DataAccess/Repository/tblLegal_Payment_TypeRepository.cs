using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLegal_Payment_TypeRepository : BaseRepository<tblLegal_Payment_Type>, ItblLegal_Payment_TypeRepository
{
 public tblLegal_Payment_TypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
