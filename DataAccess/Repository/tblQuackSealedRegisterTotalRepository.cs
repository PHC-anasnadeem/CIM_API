using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblQuackSealedRegisterTotalRepository : BaseRepository<tblQuackSealedRegisterTotal>, ItblQuackSealedRegisterTotalRepository
{
 public tblQuackSealedRegisterTotalRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
