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
public class tblNewsSourceService : ItblNewsSourceService
{
private readonly ItblNewsSourceRepository _tblNewsSourceRepository;
private readonly IUnitofWork _unitOfWork;
public tblNewsSourceService(ItblNewsSourceRepository objtblNewsSourceRepository, IUnitofWork unitOfWork)
{
 _tblNewsSourceRepository = objtblNewsSourceRepository;
 _unitOfWork = unitOfWork;
}
#region ItblNewsSourceService Members
public IEnumerable<tblNewsSource> GettblNewsSources()
{
 return _tblNewsSourceRepository.GetAll();
}
public IQueryable<tblNewsSource> GettblNewsSources(Expression<Func<tblNewsSource, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblNewsSourceRepository.GetMany(where);
}
public tblNewsSource GettblNewsSourceById(int id)
{
 return _tblNewsSourceRepository.GetById(id);
}
public void InserttblNewsSource(tblNewsSource objtblNewsSource)
{
_tblNewsSourceRepository.Add(objtblNewsSource);
_unitOfWork.Commit();
}
public void InsertBulktblNewsSource(IEnumerable<tblNewsSource> objtblNewsSource)
{
foreach (var item in objtblNewsSource)
{
 _tblNewsSourceRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblNewsSource(tblNewsSource objtblNewsSource)
{
   _tblNewsSourceRepository.Update(objtblNewsSource);
   _unitOfWork.Commit();
 }
public void DeletetblNewsSource(tblNewsSource objtblNewsSource)
{
    _tblNewsSourceRepository.Delete(objtblNewsSource);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblNewsSourceRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblNewsSourceRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblNewsSourceRepository != null)
       {
           _tblNewsSourceRepository.Dispose();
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
 ~tblNewsSourceService()
 {
     Dispose();
 }
}
}
