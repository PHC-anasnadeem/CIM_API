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
public class tblDEONameService : ItblDEONameService
{
private readonly ItblDEONameRepository _tblDEONameRepository;
private readonly IUnitofWork _unitOfWork;
public tblDEONameService(ItblDEONameRepository objtblDEONameRepository, IUnitofWork unitOfWork)
{
 _tblDEONameRepository = objtblDEONameRepository;
 _unitOfWork = unitOfWork;
}
#region ItblDEONameService Members
public IEnumerable<tblDEOName> GettblDEONames()
{
 return _tblDEONameRepository.GetAll();
}
public IQueryable<tblDEOName> GettblDEONames(Expression<Func<tblDEOName, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblDEONameRepository.GetMany(where);
}
public tblDEOName GettblDEONameById(int id)
{
 return _tblDEONameRepository.GetById(id);
}
public void InserttblDEOName(tblDEOName objtblDEOName)
{
_tblDEONameRepository.Add(objtblDEOName);
_unitOfWork.Commit();
}
public void InsertBulktblDEOName(IEnumerable<tblDEOName> objtblDEOName)
{
foreach (var item in objtblDEOName)
{
 _tblDEONameRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblDEOName(tblDEOName objtblDEOName)
{
   _tblDEONameRepository.Update(objtblDEOName);
   _unitOfWork.Commit();
 }
public void DeletetblDEOName(tblDEOName objtblDEOName)
{
    _tblDEONameRepository.Delete(objtblDEOName);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblDEONameRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblDEONameRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblDEONameRepository != null)
       {
           _tblDEONameRepository.Dispose();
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
 ~tblDEONameService()
 {
     Dispose();
 }
}
}
