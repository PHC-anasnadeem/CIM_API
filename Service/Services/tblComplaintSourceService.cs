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
public class tblComplaintSourceService : ItblComplaintSourceService
{
private readonly ItblComplaintSourceRepository _tblComplaintSourceRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaintSourceService(ItblComplaintSourceRepository objtblComplaintSourceRepository, IUnitofWork unitOfWork)
{
 _tblComplaintSourceRepository = objtblComplaintSourceRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaintSourceService Members
public IEnumerable<tblComplaintSource> GettblComplaintSources()
{
 return _tblComplaintSourceRepository.GetAll();
}
public IQueryable<tblComplaintSource> GettblComplaintSources(Expression<Func<tblComplaintSource, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaintSourceRepository.GetMany(where);
}
public tblComplaintSource GettblComplaintSourceById(int id)
{
 return _tblComplaintSourceRepository.GetById(id);
}
public void InserttblComplaintSource(tblComplaintSource objtblComplaintSource)
{
_tblComplaintSourceRepository.Add(objtblComplaintSource);
_unitOfWork.Commit();
}
public void InsertBulktblComplaintSource(IEnumerable<tblComplaintSource> objtblComplaintSource)
{
foreach (var item in objtblComplaintSource)
{
 _tblComplaintSourceRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaintSource(tblComplaintSource objtblComplaintSource)
{
   _tblComplaintSourceRepository.Update(objtblComplaintSource);
   _unitOfWork.Commit();
 }
public void DeletetblComplaintSource(tblComplaintSource objtblComplaintSource)
{
    _tblComplaintSourceRepository.Delete(objtblComplaintSource);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaintSourceRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaintSourceRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaintSourceRepository != null)
       {
           _tblComplaintSourceRepository.Dispose();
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
 ~tblComplaintSourceService()
 {
     Dispose();
 }
}
}
