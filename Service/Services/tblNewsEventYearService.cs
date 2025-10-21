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
public class tblNewsEventYearService : ItblNewsEventYearService
{
private readonly ItblNewsEventYearRepository _tblNewsEventYearRepository;
private readonly IUnitofWork _unitOfWork;
public tblNewsEventYearService(ItblNewsEventYearRepository objtblNewsEventYearRepository, IUnitofWork unitOfWork)
{
 _tblNewsEventYearRepository = objtblNewsEventYearRepository;
 _unitOfWork = unitOfWork;
}
#region ItblNewsEventYearService Members
public IEnumerable<tblNewsEventYear> GettblNewsEventYears()
{
 return _tblNewsEventYearRepository.GetAll();
}
public IQueryable<tblNewsEventYear> GettblNewsEventYears(Expression<Func<tblNewsEventYear, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblNewsEventYearRepository.GetMany(where);
}
public tblNewsEventYear GettblNewsEventYearById(int id)
{
 return _tblNewsEventYearRepository.GetById(id);
}
public void InserttblNewsEventYear(tblNewsEventYear objtblNewsEventYear)
{
_tblNewsEventYearRepository.Add(objtblNewsEventYear);
_unitOfWork.Commit();
}
public void InsertBulktblNewsEventYear(IEnumerable<tblNewsEventYear> objtblNewsEventYear)
{
foreach (var item in objtblNewsEventYear)
{
 _tblNewsEventYearRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblNewsEventYear(tblNewsEventYear objtblNewsEventYear)
{
   _tblNewsEventYearRepository.Update(objtblNewsEventYear);
   _unitOfWork.Commit();
 }
public void DeletetblNewsEventYear(tblNewsEventYear objtblNewsEventYear)
{
    _tblNewsEventYearRepository.Delete(objtblNewsEventYear);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblNewsEventYearRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblNewsEventYearRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblNewsEventYearRepository != null)
       {
           _tblNewsEventYearRepository.Dispose();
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
 ~tblNewsEventYearService()
 {
     Dispose();
 }
}
}
