using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblFacilitatorRepository : BaseRepository<tblFacilitator>, ItblFacilitatorRepository
{
 public tblFacilitatorRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
