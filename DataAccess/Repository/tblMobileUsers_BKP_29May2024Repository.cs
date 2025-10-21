using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileUsers_BKP_29May2024Repository : BaseRepository<tblMobileUsers_BKP_29May2024>, ItblMobileUsers_BKP_29May2024Repository
{
 public tblMobileUsers_BKP_29May2024Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
