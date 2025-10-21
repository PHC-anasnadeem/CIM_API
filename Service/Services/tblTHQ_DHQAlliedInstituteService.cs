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
public class tblTHQ_DHQAlliedInstituteService : ItblTHQ_DHQAlliedInstituteService
{
private readonly ItblTHQ_DHQAlliedInstituteRepository _tblTHQ_DHQAlliedInstituteRepository;
private readonly IUnitofWork _unitOfWork;
public tblTHQ_DHQAlliedInstituteService(ItblTHQ_DHQAlliedInstituteRepository objtblTHQ_DHQAlliedInstituteRepository, IUnitofWork unitOfWork)
{
 _tblTHQ_DHQAlliedInstituteRepository = objtblTHQ_DHQAlliedInstituteRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTHQ_DHQAlliedInstituteService Members
public IEnumerable<tblTHQ_DHQAlliedInstitute> GettblTHQ_DHQAlliedInstitutes()
{
 return _tblTHQ_DHQAlliedInstituteRepository.GetAll();
}
public IQueryable<tblTHQ_DHQAlliedInstitute> GettblTHQ_DHQAlliedInstitutes(Expression<Func<tblTHQ_DHQAlliedInstitute, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTHQ_DHQAlliedInstituteRepository.GetMany(where);
}
public tblTHQ_DHQAlliedInstitute GettblTHQ_DHQAlliedInstituteById(int id)
{
 return _tblTHQ_DHQAlliedInstituteRepository.GetById(id);
}
public void InserttblTHQ_DHQAlliedInstitute(tblTHQ_DHQAlliedInstitute objtblTHQ_DHQAlliedInstitute)
{
_tblTHQ_DHQAlliedInstituteRepository.Add(objtblTHQ_DHQAlliedInstitute);
_unitOfWork.Commit();
}
public void InsertBulktblTHQ_DHQAlliedInstitute(IEnumerable<tblTHQ_DHQAlliedInstitute> objtblTHQ_DHQAlliedInstitute)
{
foreach (var item in objtblTHQ_DHQAlliedInstitute)
{
 _tblTHQ_DHQAlliedInstituteRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTHQ_DHQAlliedInstitute(tblTHQ_DHQAlliedInstitute objtblTHQ_DHQAlliedInstitute)
{
   _tblTHQ_DHQAlliedInstituteRepository.Update(objtblTHQ_DHQAlliedInstitute);
   _unitOfWork.Commit();
 }
public void DeletetblTHQ_DHQAlliedInstitute(tblTHQ_DHQAlliedInstitute objtblTHQ_DHQAlliedInstitute)
{
    _tblTHQ_DHQAlliedInstituteRepository.Delete(objtblTHQ_DHQAlliedInstitute);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTHQ_DHQAlliedInstituteRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTHQ_DHQAlliedInstituteRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTHQ_DHQAlliedInstituteRepository != null)
       {
           _tblTHQ_DHQAlliedInstituteRepository.Dispose();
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
 ~tblTHQ_DHQAlliedInstituteService()
 {
     Dispose();
 }
}
}
