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
public class tblTHQ_DHQInfo_AlliedInstituteService : ItblTHQ_DHQInfo_AlliedInstituteService
{
private readonly ItblTHQ_DHQInfo_AlliedInstituteRepository _tblTHQ_DHQInfo_AlliedInstituteRepository;
private readonly IUnitofWork _unitOfWork;
public tblTHQ_DHQInfo_AlliedInstituteService(ItblTHQ_DHQInfo_AlliedInstituteRepository objtblTHQ_DHQInfo_AlliedInstituteRepository, IUnitofWork unitOfWork)
{
 _tblTHQ_DHQInfo_AlliedInstituteRepository = objtblTHQ_DHQInfo_AlliedInstituteRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTHQ_DHQInfo_AlliedInstituteService Members
public IEnumerable<tblTHQ_DHQInfo_AlliedInstitute> GettblTHQ_DHQInfo_AlliedInstitutes()
{
 return _tblTHQ_DHQInfo_AlliedInstituteRepository.GetAll();
}
public IQueryable<tblTHQ_DHQInfo_AlliedInstitute> GettblTHQ_DHQInfo_AlliedInstitutes(Expression<Func<tblTHQ_DHQInfo_AlliedInstitute, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTHQ_DHQInfo_AlliedInstituteRepository.GetMany(where);
}
public tblTHQ_DHQInfo_AlliedInstitute GettblTHQ_DHQInfo_AlliedInstituteById(int id)
{
 return _tblTHQ_DHQInfo_AlliedInstituteRepository.GetById(id);
}
public void InserttblTHQ_DHQInfo_AlliedInstitute(tblTHQ_DHQInfo_AlliedInstitute objtblTHQ_DHQInfo_AlliedInstitute)
{
_tblTHQ_DHQInfo_AlliedInstituteRepository.Add(objtblTHQ_DHQInfo_AlliedInstitute);
_unitOfWork.Commit();
}
public void InsertBulktblTHQ_DHQInfo_AlliedInstitute(IEnumerable<tblTHQ_DHQInfo_AlliedInstitute> objtblTHQ_DHQInfo_AlliedInstitute)
{
foreach (var item in objtblTHQ_DHQInfo_AlliedInstitute)
{
 _tblTHQ_DHQInfo_AlliedInstituteRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTHQ_DHQInfo_AlliedInstitute(tblTHQ_DHQInfo_AlliedInstitute objtblTHQ_DHQInfo_AlliedInstitute)
{
   _tblTHQ_DHQInfo_AlliedInstituteRepository.Update(objtblTHQ_DHQInfo_AlliedInstitute);
   _unitOfWork.Commit();
 }
public void DeletetblTHQ_DHQInfo_AlliedInstitute(tblTHQ_DHQInfo_AlliedInstitute objtblTHQ_DHQInfo_AlliedInstitute)
{
    _tblTHQ_DHQInfo_AlliedInstituteRepository.Delete(objtblTHQ_DHQInfo_AlliedInstitute);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTHQ_DHQInfo_AlliedInstituteRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTHQ_DHQInfo_AlliedInstituteRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTHQ_DHQInfo_AlliedInstituteRepository != null)
       {
           _tblTHQ_DHQInfo_AlliedInstituteRepository.Dispose();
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
 ~tblTHQ_DHQInfo_AlliedInstituteService()
 {
     Dispose();
 }
}
}
