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
public class tblHCEService : ItblHCEService
{
private readonly ItblHCERepository _tblHCERepository;
private readonly IUnitofWork _unitOfWork;
public tblHCEService(ItblHCERepository objtblHCERepository, IUnitofWork unitOfWork)
{
 _tblHCERepository = objtblHCERepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCEService Members
public IEnumerable<tblHCE> GettblHCEs()
{
 return _tblHCERepository.GetAll();
}
public IQueryable<tblHCE> GettblHCEs(Expression<Func<tblHCE, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCERepository.GetMany(where);
}
public tblHCE GettblHCEById(int id)
{
 return _tblHCERepository.GetById(id);
}
public void InserttblHCE(tblHCE objtblHCE)
{
_tblHCERepository.Add(objtblHCE);
_unitOfWork.Commit();
}
public void InsertBulktblHCE(IEnumerable<tblHCE> objtblHCE)
{
foreach (var item in objtblHCE)
{
 _tblHCERepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCE(tblHCE objtblHCE)
{
   _tblHCERepository.Update(objtblHCE);
   _unitOfWork.Commit();
 }
public void DeletetblHCE(tblHCE objtblHCE)
{
    _tblHCERepository.Delete(objtblHCE);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCERepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCERepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCERepository != null)
       {
           _tblHCERepository.Dispose();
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
 ~tblHCEService()
 {
     Dispose();
 }
}
}
