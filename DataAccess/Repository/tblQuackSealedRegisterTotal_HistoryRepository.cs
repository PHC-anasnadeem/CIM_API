using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblQuackSealedRegisterTotal_HistoryRepository : BaseRepository<tblQuackSealedRegisterTotal_History>, ItblQuackSealedRegisterTotal_HistoryRepository
{
 public tblQuackSealedRegisterTotal_HistoryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
