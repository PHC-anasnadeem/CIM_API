using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class Litigation_File_DetailRepository : BaseRepository<Litigation_File_Detail>, ILitigation_File_DetailRepository
{
 public Litigation_File_DetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
