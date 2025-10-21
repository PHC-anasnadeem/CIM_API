using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCaseLitigation_02Nov2021Repository : BaseRepository<tblCaseLitigation_02Nov2021>, ItblCaseLitigation_02Nov2021Repository
{
 public tblCaseLitigation_02Nov2021Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
