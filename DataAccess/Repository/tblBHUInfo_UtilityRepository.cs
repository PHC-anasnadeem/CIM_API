using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBHUInfo_UtilityRepository : BaseRepository<tblBHUInfo_Utility>, ItblBHUInfo_UtilityRepository
{
 public tblBHUInfo_UtilityRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
