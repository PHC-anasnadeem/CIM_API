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
public class tbl_hce_address_censusService : Itbl_hce_address_censusService
{
private readonly Itbl_hce_address_censusRepository _tbl_hce_address_censusRepository;
private readonly IUnitofWork _unitOfWork;
public tbl_hce_address_censusService(Itbl_hce_address_censusRepository objtbl_hce_address_censusRepository, IUnitofWork unitOfWork)
{
 _tbl_hce_address_censusRepository = objtbl_hce_address_censusRepository;
 _unitOfWork = unitOfWork;
}
#region Itbl_hce_address_censusService Members
public IEnumerable<tbl_hce_address_census> Gettbl_hce_address_censuss()
{
 return _tbl_hce_address_censusRepository.GetAll();
}
public IQueryable<tbl_hce_address_census> Gettbl_hce_address_censuss(Expression<Func<tbl_hce_address_census, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tbl_hce_address_censusRepository.GetMany(where);
}
public tbl_hce_address_census Gettbl_hce_address_censusById(int id)
{
 return _tbl_hce_address_censusRepository.GetById(id);
}
public void Inserttbl_hce_address_census(tbl_hce_address_census objtbl_hce_address_census)
{
_tbl_hce_address_censusRepository.Add(objtbl_hce_address_census);
_unitOfWork.Commit();
}
public void InsertBulktbl_hce_address_census(IEnumerable<tbl_hce_address_census> objtbl_hce_address_census)
{
foreach (var item in objtbl_hce_address_census)
{
 _tbl_hce_address_censusRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatetbl_hce_address_census(tbl_hce_address_census objtbl_hce_address_census)
{
   _tbl_hce_address_censusRepository.Update(objtbl_hce_address_census);
   _unitOfWork.Commit();
 }
public void Deletetbl_hce_address_census(tbl_hce_address_census objtbl_hce_address_census)
{
    _tbl_hce_address_censusRepository.Delete(objtbl_hce_address_census);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tbl_hce_address_censusRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tbl_hce_address_censusRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tbl_hce_address_censusRepository != null)
       {
           _tbl_hce_address_censusRepository.Dispose();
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
 ~tbl_hce_address_censusService()
 {
     Dispose();
 }
}
}
