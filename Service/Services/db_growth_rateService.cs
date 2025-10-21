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
public class db_growth_rateService : Idb_growth_rateService
{
private readonly Idb_growth_rateRepository _db_growth_rateRepository;
private readonly IUnitofWork _unitOfWork;
public db_growth_rateService(Idb_growth_rateRepository objdb_growth_rateRepository, IUnitofWork unitOfWork)
{
 _db_growth_rateRepository = objdb_growth_rateRepository;
 _unitOfWork = unitOfWork;
}
#region Idb_growth_rateService Members
public IEnumerable<db_growth_rate> Getdb_growth_rates()
{
 return _db_growth_rateRepository.GetAll();
}
public IQueryable<db_growth_rate> Getdb_growth_rates(Expression<Func<db_growth_rate, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _db_growth_rateRepository.GetMany(where);
}
public db_growth_rate Getdb_growth_rateById(int id)
{
 return _db_growth_rateRepository.GetById(id);
}
public void Insertdb_growth_rate(db_growth_rate objdb_growth_rate)
{
_db_growth_rateRepository.Add(objdb_growth_rate);
_unitOfWork.Commit();
}
public void InsertBulkdb_growth_rate(IEnumerable<db_growth_rate> objdb_growth_rate)
{
foreach (var item in objdb_growth_rate)
{
 _db_growth_rateRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatedb_growth_rate(db_growth_rate objdb_growth_rate)
{
   _db_growth_rateRepository.Update(objdb_growth_rate);
   _unitOfWork.Commit();
 }
public void Deletedb_growth_rate(db_growth_rate objdb_growth_rate)
{
    _db_growth_rateRepository.Delete(objdb_growth_rate);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _db_growth_rateRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _db_growth_rateRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_db_growth_rateRepository != null)
       {
           _db_growth_rateRepository.Dispose();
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
 ~db_growth_rateService()
 {
     Dispose();
 }
}
}
