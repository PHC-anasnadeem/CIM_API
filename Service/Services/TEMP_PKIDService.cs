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
public class TEMP_PKIDService : ITEMP_PKIDService
{
private readonly ITEMP_PKIDRepository _TEMP_PKIDRepository;
private readonly IUnitofWork _unitOfWork;
public TEMP_PKIDService(ITEMP_PKIDRepository objTEMP_PKIDRepository, IUnitofWork unitOfWork)
{
 _TEMP_PKIDRepository = objTEMP_PKIDRepository;
 _unitOfWork = unitOfWork;
}
#region ITEMP_PKIDService Members
public IEnumerable<TEMP_PKID> GetTEMP_PKIDs()
{
 return _TEMP_PKIDRepository.GetAll();
}
public IQueryable<TEMP_PKID> GetTEMP_PKIDs(Expression<Func<TEMP_PKID, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _TEMP_PKIDRepository.GetMany(where);
}
public TEMP_PKID GetTEMP_PKIDById(int id)
{
 return _TEMP_PKIDRepository.GetById(id);
}
public void InsertTEMP_PKID(TEMP_PKID objTEMP_PKID)
{
_TEMP_PKIDRepository.Add(objTEMP_PKID);
_unitOfWork.Commit();
}
public void InsertBulkTEMP_PKID(IEnumerable<TEMP_PKID> objTEMP_PKID)
{
foreach (var item in objTEMP_PKID)
{
 _TEMP_PKIDRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateTEMP_PKID(TEMP_PKID objTEMP_PKID)
{
   _TEMP_PKIDRepository.Update(objTEMP_PKID);
   _unitOfWork.Commit();
 }
public void DeleteTEMP_PKID(TEMP_PKID objTEMP_PKID)
{
    _TEMP_PKIDRepository.Delete(objTEMP_PKID);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _TEMP_PKIDRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _TEMP_PKIDRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_TEMP_PKIDRepository != null)
       {
           _TEMP_PKIDRepository.Dispose();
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
 ~TEMP_PKIDService()
 {
     Dispose();
 }
}
}
