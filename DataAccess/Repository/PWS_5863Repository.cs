using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class PWS_5863Repository : BaseRepository<PWS_5863>, IPWS_5863Repository
{
 public PWS_5863Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
