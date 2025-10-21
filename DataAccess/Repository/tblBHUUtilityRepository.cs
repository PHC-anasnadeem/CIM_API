using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBHUUtilityRepository : BaseRepository<tblBHUUtility>, ItblBHUUtilityRepository
{
 public tblBHUUtilityRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
