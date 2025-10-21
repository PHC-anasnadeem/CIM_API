using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository : BaseRepository<tblComplaint_Nature_of_Harm_Done_Detail_Transaction>, ItblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository
{
 public tblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
