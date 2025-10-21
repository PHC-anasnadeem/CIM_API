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
public class tblBOCReferralToService : ItblBOCReferralToService
{
private readonly ItblBOCReferralToRepository _tblBOCReferralToRepository;
private readonly IUnitofWork _unitOfWork;
public tblBOCReferralToService(ItblBOCReferralToRepository objtblBOCReferralToRepository, IUnitofWork unitOfWork)
{
 _tblBOCReferralToRepository = objtblBOCReferralToRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBOCReferralToService Members
public IEnumerable<tblBOCReferralTo> GettblBOCReferralTos()
{
 return _tblBOCReferralToRepository.GetAll();
}
public IQueryable<tblBOCReferralTo> GettblBOCReferralTos(Expression<Func<tblBOCReferralTo, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBOCReferralToRepository.GetMany(where);
}
public tblBOCReferralTo GettblBOCReferralToById(int id)
{
 return _tblBOCReferralToRepository.GetById(id);
}
public void InserttblBOCReferralTo(tblBOCReferralTo objtblBOCReferralTo)
{
_tblBOCReferralToRepository.Add(objtblBOCReferralTo);
_unitOfWork.Commit();
}
public void InsertBulktblBOCReferralTo(IEnumerable<tblBOCReferralTo> objtblBOCReferralTo)
{
foreach (var item in objtblBOCReferralTo)
{
 _tblBOCReferralToRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBOCReferralTo(tblBOCReferralTo objtblBOCReferralTo)
{
   _tblBOCReferralToRepository.Update(objtblBOCReferralTo);
   _unitOfWork.Commit();
 }
public void DeletetblBOCReferralTo(tblBOCReferralTo objtblBOCReferralTo)
{
    _tblBOCReferralToRepository.Delete(objtblBOCReferralTo);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBOCReferralToRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBOCReferralToRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBOCReferralToRepository != null)
       {
           _tblBOCReferralToRepository.Dispose();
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
 ~tblBOCReferralToService()
 {
     Dispose();
 }
}
}
