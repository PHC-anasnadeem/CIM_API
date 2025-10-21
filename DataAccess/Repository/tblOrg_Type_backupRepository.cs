using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblOrg_Type_backupRepository : BaseRepository<tblOrg_Type_backup>, ItblOrg_Type_backupRepository
{
 public tblOrg_Type_backupRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
