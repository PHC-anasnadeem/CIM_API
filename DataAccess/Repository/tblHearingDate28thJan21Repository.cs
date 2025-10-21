using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHearingDate28thJan21Repository : BaseRepository<tblHearingDate28thJan21>, ItblHearingDate28thJan21Repository
{
 public tblHearingDate28thJan21Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
