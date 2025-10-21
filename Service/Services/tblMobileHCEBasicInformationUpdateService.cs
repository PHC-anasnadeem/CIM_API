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
public class tblMobileHCEBasicInformationUpdateService : ItblMobileHCEBasicInformationUpdateService
{
private readonly ItblMobileHCEBasicInformationUpdateRepository _tblMobileHCEBasicInformationUpdateRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileHCEBasicInformationUpdateService(ItblMobileHCEBasicInformationUpdateRepository objtblMobileHCEBasicInformationUpdateRepository, IUnitofWork unitOfWork)
{
 _tblMobileHCEBasicInformationUpdateRepository = objtblMobileHCEBasicInformationUpdateRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileHCEBasicInformationUpdateService Members
public IEnumerable<tblMobileHCEBasicInformationUpdate> GettblMobileHCEBasicInformationUpdates()
{
 return _tblMobileHCEBasicInformationUpdateRepository.GetAll();
}
public IQueryable<tblMobileHCEBasicInformationUpdate> GettblMobileHCEBasicInformationUpdates(Expression<Func<tblMobileHCEBasicInformationUpdate, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileHCEBasicInformationUpdateRepository.GetMany(where);
}
public tblMobileHCEBasicInformationUpdate GettblMobileHCEBasicInformationUpdateById(int id)
{
 return _tblMobileHCEBasicInformationUpdateRepository.GetById(id);
}
public void InserttblMobileHCEBasicInformationUpdate(tblMobileHCEBasicInformationUpdate objtblMobileHCEBasicInformationUpdate)
{
_tblMobileHCEBasicInformationUpdateRepository.Add(objtblMobileHCEBasicInformationUpdate);
_unitOfWork.Commit();
}
public void InsertBulktblMobileHCEBasicInformationUpdate(IEnumerable<tblMobileHCEBasicInformationUpdate> objtblMobileHCEBasicInformationUpdate)
{
foreach (var item in objtblMobileHCEBasicInformationUpdate)
{
 _tblMobileHCEBasicInformationUpdateRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileHCEBasicInformationUpdate(tblMobileHCEBasicInformationUpdate objtblMobileHCEBasicInformationUpdate)
{
   _tblMobileHCEBasicInformationUpdateRepository.Update(objtblMobileHCEBasicInformationUpdate);
   _unitOfWork.Commit();
 }
public void DeletetblMobileHCEBasicInformationUpdate(tblMobileHCEBasicInformationUpdate objtblMobileHCEBasicInformationUpdate)
{
    _tblMobileHCEBasicInformationUpdateRepository.Delete(objtblMobileHCEBasicInformationUpdate);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileHCEBasicInformationUpdateRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileHCEBasicInformationUpdateRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileHCEBasicInformationUpdateRepository != null)
       {
           _tblMobileHCEBasicInformationUpdateRepository.Dispose();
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
 ~tblMobileHCEBasicInformationUpdateService()
 {
     Dispose();
 }
}
}
