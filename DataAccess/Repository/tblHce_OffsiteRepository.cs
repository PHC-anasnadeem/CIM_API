using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHce_OffsiteRepository : BaseRepository<tblHce_Offsite>, ItblHce_OffsiteRepository
{
 public tblHce_OffsiteRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
