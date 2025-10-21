using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblAQC_PaymentsRepository : BaseRepository<tblAQC_Payments>, ItblAQC_PaymentsRepository
{
 public tblAQC_PaymentsRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
