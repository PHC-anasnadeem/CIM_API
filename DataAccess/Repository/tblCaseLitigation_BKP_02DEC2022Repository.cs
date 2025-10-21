using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCaseLitigation_BKP_02DEC2022Repository : BaseRepository<tblCaseLitigation_BKP_02DEC2022>, ItblCaseLitigation_BKP_02DEC2022Repository
{
 public tblCaseLitigation_BKP_02DEC2022Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
