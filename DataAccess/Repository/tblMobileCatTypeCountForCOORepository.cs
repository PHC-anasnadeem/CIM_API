using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileCatTypeCountForCOORepository : BaseRepository<tblMobileCatTypeCountForCOO>, ItblMobileCatTypeCountForCOORepository
{
 public tblMobileCatTypeCountForCOORepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
