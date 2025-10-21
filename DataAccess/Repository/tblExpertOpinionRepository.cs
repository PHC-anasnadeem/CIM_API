using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblExpertOpinionRepository : BaseRepository<tblExpertOpinion>, ItblExpertOpinionRepository
{
 public tblExpertOpinionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
