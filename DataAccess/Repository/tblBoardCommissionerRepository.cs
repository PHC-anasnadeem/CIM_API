using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBoardCommissionerRepository : BaseRepository<tblBoardCommissioner>, ItblBoardCommissionerRepository
{
 public tblBoardCommissionerRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
