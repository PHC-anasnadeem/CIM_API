using System.Collections.Generic;
using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
using Microsoft.Data.SqlClient;
using System.Collections;
using Service.Contracts;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
using System;
namespace Service.Services
{
public class db_growth_rate_detailService : Idb_growth_rate_detailService
{
private readonly Idb_growth_rate_detailRepository _db_growth_rate_detailRepository;
private readonly IUnitofWork _unitOfWork;
public db_growth_rate_detailService(Idb_growth_rate_detailRepository objdb_growth_rate_detailRepository, IUnitofWork unitOfWork)
{
 _db_growth_rate_detailRepository = objdb_growth_rate_detailRepository;
 _unitOfWork = unitOfWork;
}
#region Idb_growth_rate_detailService Members
public IEnumerable<db_growth_rate_detail> Getdb_growth_rate_details()
{
 return _db_growth_rate_detailRepository.GetAll();
}
public IQueryable<db_growth_rate_detail> Getdb_growth_rate_details(Expression<Func<db_growth_rate_detail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _db_growth_rate_detailRepository.GetMany(where);
}
public db_growth_rate_detail Getdb_growth_rate_detailById(int id)
{
 return _db_growth_rate_detailRepository.GetById(id);
}
public void Insertdb_growth_rate_detail(db_growth_rate_detail objdb_growth_rate_detail)
{
_db_growth_rate_detailRepository.Add(objdb_growth_rate_detail);
_unitOfWork.Commit();
}
public void InsertBulkdb_growth_rate_detail(IEnumerable<db_growth_rate_detail> objdb_growth_rate_detail)
{
foreach (var item in objdb_growth_rate_detail)
{
 _db_growth_rate_detailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatedb_growth_rate_detail(db_growth_rate_detail objdb_growth_rate_detail)
{
   _db_growth_rate_detailRepository.Update(objdb_growth_rate_detail);
   _unitOfWork.Commit();
 }
public void Deletedb_growth_rate_detail(db_growth_rate_detail objdb_growth_rate_detail)
{
    _db_growth_rate_detailRepository.Delete(objdb_growth_rate_detail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _db_growth_rate_detailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _db_growth_rate_detailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_db_growth_rate_detailRepository != null)
       {
           _db_growth_rate_detailRepository.Dispose();
       }
       if (_unitOfWork != null)
       {
           _unitOfWork.Dispose();
       }
   }
 }
 public void Dispose()
 {
     Dispose(true);
    GC.SuppressFinalize(this);
}
 ~db_growth_rate_detailService()
 {
     Dispose();
 }
}
}
