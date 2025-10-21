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
public class tblMobileDataProvidedSourceService : ItblMobileDataProvidedSourceService
{
private readonly ItblMobileDataProvidedSourceRepository _tblMobileDataProvidedSourceRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileDataProvidedSourceService(ItblMobileDataProvidedSourceRepository objtblMobileDataProvidedSourceRepository, IUnitofWork unitOfWork)
{
 _tblMobileDataProvidedSourceRepository = objtblMobileDataProvidedSourceRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileDataProvidedSourceService Members
public IEnumerable<tblMobileDataProvidedSource> GettblMobileDataProvidedSources()
{
 return _tblMobileDataProvidedSourceRepository.GetAll();
}
public IQueryable<tblMobileDataProvidedSource> GettblMobileDataProvidedSources(Expression<Func<tblMobileDataProvidedSource, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileDataProvidedSourceRepository.GetMany(where);
}
public tblMobileDataProvidedSource GettblMobileDataProvidedSourceById(int id)
{
 return _tblMobileDataProvidedSourceRepository.GetById(id);
}
public void InserttblMobileDataProvidedSource(tblMobileDataProvidedSource objtblMobileDataProvidedSource)
{
_tblMobileDataProvidedSourceRepository.Add(objtblMobileDataProvidedSource);
_unitOfWork.Commit();
}
public void InsertBulktblMobileDataProvidedSource(IEnumerable<tblMobileDataProvidedSource> objtblMobileDataProvidedSource)
{
foreach (var item in objtblMobileDataProvidedSource)
{
 _tblMobileDataProvidedSourceRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileDataProvidedSource(tblMobileDataProvidedSource objtblMobileDataProvidedSource)
{
   _tblMobileDataProvidedSourceRepository.Update(objtblMobileDataProvidedSource);
   _unitOfWork.Commit();
 }
public void DeletetblMobileDataProvidedSource(tblMobileDataProvidedSource objtblMobileDataProvidedSource)
{
    _tblMobileDataProvidedSourceRepository.Delete(objtblMobileDataProvidedSource);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileDataProvidedSourceRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileDataProvidedSourceRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileDataProvidedSourceRepository != null)
       {
           _tblMobileDataProvidedSourceRepository.Dispose();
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
 ~tblMobileDataProvidedSourceService()
 {
     Dispose();
 }
}
}
