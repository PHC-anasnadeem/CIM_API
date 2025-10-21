using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblImportDistrictGovtDataRepository : BaseRepository<tblImportDistrictGovtData>, ItblImportDistrictGovtDataRepository
{
 public tblImportDistrictGovtDataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
