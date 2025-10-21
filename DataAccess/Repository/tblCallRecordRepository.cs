using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCallRecordRepository : BaseRepository<tblCallRecord>, ItblCallRecordRepository
{
 public tblCallRecordRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
