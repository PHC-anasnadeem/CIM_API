using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMSDS_RequestRepository : BaseRepository<tblMSDS_Request>, ItblMSDS_RequestRepository
{
 public tblMSDS_RequestRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
