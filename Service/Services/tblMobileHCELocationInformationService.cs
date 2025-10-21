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
public class tblMobileHCELocationInformationService : ItblMobileHCELocationInformationService
{
private readonly ItblMobileHCELocationInformationRepository _tblMobileHCELocationInformationRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileHCELocationInformationService(ItblMobileHCELocationInformationRepository objtblMobileHCELocationInformationRepository, IUnitofWork unitOfWork)
{
 _tblMobileHCELocationInformationRepository = objtblMobileHCELocationInformationRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileHCELocationInformationService Members
public IEnumerable<tblMobileHCELocationInformation> GettblMobileHCELocationInformations()
{
 return _tblMobileHCELocationInformationRepository.GetAll();
}
public IQueryable<tblMobileHCELocationInformation> GettblMobileHCELocationInformations(Expression<Func<tblMobileHCELocationInformation, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileHCELocationInformationRepository.GetMany(where);
}
public tblMobileHCELocationInformation GettblMobileHCELocationInformationById(int id)
{
 return _tblMobileHCELocationInformationRepository.GetById(id);
}
public void InserttblMobileHCELocationInformation(tblMobileHCELocationInformation objtblMobileHCELocationInformation)
{
_tblMobileHCELocationInformationRepository.Add(objtblMobileHCELocationInformation);
_unitOfWork.Commit();
}
public void InsertBulktblMobileHCELocationInformation(IEnumerable<tblMobileHCELocationInformation> objtblMobileHCELocationInformation)
{
foreach (var item in objtblMobileHCELocationInformation)
{
 _tblMobileHCELocationInformationRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileHCELocationInformation(tblMobileHCELocationInformation objtblMobileHCELocationInformation)
{
   _tblMobileHCELocationInformationRepository.Update(objtblMobileHCELocationInformation);
   _unitOfWork.Commit();
 }
public void DeletetblMobileHCELocationInformation(tblMobileHCELocationInformation objtblMobileHCELocationInformation)
{
    _tblMobileHCELocationInformationRepository.Delete(objtblMobileHCELocationInformation);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileHCELocationInformationRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileHCELocationInformationRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileHCELocationInformationRepository != null)
       {
           _tblMobileHCELocationInformationRepository.Dispose();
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
 ~tblMobileHCELocationInformationService()
 {
     Dispose();
 }
}
}
