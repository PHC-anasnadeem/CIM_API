using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class Quack_Census_2024Repository : BaseRepository<Quack_Census_2024>, IQuack_Census_2024Repository
{
 public Quack_Census_2024Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
