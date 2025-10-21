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
public class tblFollowUpService : ItblFollowUpService
{
private readonly ItblFollowUpRepository _tblFollowUpRepository;
private readonly IUnitofWork _unitOfWork;
public tblFollowUpService(ItblFollowUpRepository objtblFollowUpRepository, IUnitofWork unitOfWork)
{
 _tblFollowUpRepository = objtblFollowUpRepository;
 _unitOfWork = unitOfWork;
}
#region ItblFollowUpService Members
public IEnumerable<tblFollowUp> GettblFollowUps()
{
 return _tblFollowUpRepository.GetAll();
}
public IQueryable<tblFollowUp> GettblFollowUps(Expression<Func<tblFollowUp, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblFollowUpRepository.GetMany(where);
}
public tblFollowUp GettblFollowUpById(int id)
{
 return _tblFollowUpRepository.GetById(id);
}
public void InserttblFollowUp(tblFollowUp objtblFollowUp)
{
_tblFollowUpRepository.Add(objtblFollowUp);
_unitOfWork.Commit();
}
public void InsertBulktblFollowUp(IEnumerable<tblFollowUp> objtblFollowUp)
{
foreach (var item in objtblFollowUp)
{
 _tblFollowUpRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblFollowUp(tblFollowUp objtblFollowUp)
{
   _tblFollowUpRepository.Update(objtblFollowUp);
   _unitOfWork.Commit();
 }
public void DeletetblFollowUp(tblFollowUp objtblFollowUp)
{
    _tblFollowUpRepository.Delete(objtblFollowUp);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblFollowUpRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblFollowUpRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblFollowUpRepository != null)
       {
           _tblFollowUpRepository.Dispose();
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
 ~tblFollowUpService()
 {
     Dispose();
 }
}
}
