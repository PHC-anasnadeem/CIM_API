using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tbl_HCETraining_tempRepository : BaseRepository<tbl_HCETraining_temp>, Itbl_HCETraining_tempRepository
{
 public tbl_HCETraining_tempRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
