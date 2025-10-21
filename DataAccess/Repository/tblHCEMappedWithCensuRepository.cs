using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCEMappedWithCensuRepository : BaseRepository<tblHCEMappedWithCensu>, ItblHCEMappedWithCensuRepository
{
 public tblHCEMappedWithCensuRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
