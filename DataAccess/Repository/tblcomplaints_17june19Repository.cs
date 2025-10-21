using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblcomplaints_17june19Repository : BaseRepository<tblcomplaints_17june19>, Itblcomplaints_17june19Repository
{
 public tblcomplaints_17june19Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
