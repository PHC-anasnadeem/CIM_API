using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class job_ins_db_gr_errorRepository : BaseRepository<job_ins_db_gr_error>, Ijob_ins_db_gr_errorRepository
{
 public job_ins_db_gr_errorRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
