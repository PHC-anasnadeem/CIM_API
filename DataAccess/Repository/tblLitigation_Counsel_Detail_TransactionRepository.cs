using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLitigation_Counsel_Detail_TransactionRepository : BaseRepository<tblLitigation_Counsel_Detail_Transaction>, ItblLitigation_Counsel_Detail_TransactionRepository
{
 public tblLitigation_Counsel_Detail_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
