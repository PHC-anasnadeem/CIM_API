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
public class tblQuackSourceService : ItblQuackSourceService
{
private readonly ItblQuackSourceRepository _tblQuackSourceRepository;
private readonly IUnitofWork _unitOfWork;
public tblQuackSourceService(ItblQuackSourceRepository objtblQuackSourceRepository, IUnitofWork unitOfWork)
{
 _tblQuackSourceRepository = objtblQuackSourceRepository;
 _unitOfWork = unitOfWork;
}
#region ItblQuackSourceService Members
public IEnumerable<tblQuackSource> GettblQuackSources()
{
 return _tblQuackSourceRepository.GetAll();
}
public IQueryable<tblQuackSource> GettblQuackSources(Expression<Func<tblQuackSource, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblQuackSourceRepository.GetMany(where);
}
public tblQuackSource GettblQuackSourceById(int id)
{
 return _tblQuackSourceRepository.GetById(id);
}
public void InserttblQuackSource(tblQuackSource objtblQuackSource)
{
_tblQuackSourceRepository.Add(objtblQuackSource);
_unitOfWork.Commit();
}
public void InsertBulktblQuackSource(IEnumerable<tblQuackSource> objtblQuackSource)
{
foreach (var item in objtblQuackSource)
{
 _tblQuackSourceRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblQuackSource(tblQuackSource objtblQuackSource)
{
   _tblQuackSourceRepository.Update(objtblQuackSource);
   _unitOfWork.Commit();
 }
public void DeletetblQuackSource(tblQuackSource objtblQuackSource)
{
    _tblQuackSourceRepository.Delete(objtblQuackSource);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblQuackSourceRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblQuackSourceRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblQuackSourceRepository != null)
       {
           _tblQuackSourceRepository.Dispose();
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
 ~tblQuackSourceService()
 {
     Dispose();
 }
}
}
