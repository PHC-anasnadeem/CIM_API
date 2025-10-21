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
public class tblCensusCompleteData_duplicate_IDService : ItblCensusCompleteData_duplicate_IDService
{
private readonly ItblCensusCompleteData_duplicate_IDRepository _tblCensusCompleteData_duplicate_IDRepository;
private readonly IUnitofWork _unitOfWork;
public tblCensusCompleteData_duplicate_IDService(ItblCensusCompleteData_duplicate_IDRepository objtblCensusCompleteData_duplicate_IDRepository, IUnitofWork unitOfWork)
{
 _tblCensusCompleteData_duplicate_IDRepository = objtblCensusCompleteData_duplicate_IDRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCensusCompleteData_duplicate_IDService Members
public IEnumerable<tblCensusCompleteData_duplicate_ID> GettblCensusCompleteData_duplicate_IDs()
{
 return _tblCensusCompleteData_duplicate_IDRepository.GetAll();
}
public IQueryable<tblCensusCompleteData_duplicate_ID> GettblCensusCompleteData_duplicate_IDs(Expression<Func<tblCensusCompleteData_duplicate_ID, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCensusCompleteData_duplicate_IDRepository.GetMany(where);
}
public tblCensusCompleteData_duplicate_ID GettblCensusCompleteData_duplicate_IDById(int id)
{
 return _tblCensusCompleteData_duplicate_IDRepository.GetById(id);
}
public void InserttblCensusCompleteData_duplicate_ID(tblCensusCompleteData_duplicate_ID objtblCensusCompleteData_duplicate_ID)
{
_tblCensusCompleteData_duplicate_IDRepository.Add(objtblCensusCompleteData_duplicate_ID);
_unitOfWork.Commit();
}
public void InsertBulktblCensusCompleteData_duplicate_ID(IEnumerable<tblCensusCompleteData_duplicate_ID> objtblCensusCompleteData_duplicate_ID)
{
foreach (var item in objtblCensusCompleteData_duplicate_ID)
{
 _tblCensusCompleteData_duplicate_IDRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCensusCompleteData_duplicate_ID(tblCensusCompleteData_duplicate_ID objtblCensusCompleteData_duplicate_ID)
{
   _tblCensusCompleteData_duplicate_IDRepository.Update(objtblCensusCompleteData_duplicate_ID);
   _unitOfWork.Commit();
 }
public void DeletetblCensusCompleteData_duplicate_ID(tblCensusCompleteData_duplicate_ID objtblCensusCompleteData_duplicate_ID)
{
    _tblCensusCompleteData_duplicate_IDRepository.Delete(objtblCensusCompleteData_duplicate_ID);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCensusCompleteData_duplicate_IDRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCensusCompleteData_duplicate_IDRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCensusCompleteData_duplicate_IDRepository != null)
       {
           _tblCensusCompleteData_duplicate_IDRepository.Dispose();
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
 ~tblCensusCompleteData_duplicate_IDService()
 {
     Dispose();
 }
}
}
