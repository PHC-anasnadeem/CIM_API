using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMSDS_RequestTypeRepository : BaseRepository<tblMSDS_RequestType>, ItblMSDS_RequestTypeRepository
{
 public tblMSDS_RequestTypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
