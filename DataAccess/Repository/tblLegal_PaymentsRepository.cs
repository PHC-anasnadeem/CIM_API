using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLegal_PaymentsRepository : BaseRepository<tblLegal_Payments>, ItblLegal_PaymentsRepository
{
 public tblLegal_PaymentsRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
