using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaint_PaymentsRepository : BaseRepository<tblComplaint_Payments>, ItblComplaint_PaymentsRepository
{
 public tblComplaint_PaymentsRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
