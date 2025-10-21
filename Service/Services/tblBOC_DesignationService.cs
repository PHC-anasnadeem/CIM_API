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
public class tblBOC_DesignationService : ItblBOC_DesignationService
{
private readonly ItblBOC_DesignationRepository _tblBOC_DesignationRepository;
private readonly IUnitofWork _unitOfWork;
public tblBOC_DesignationService(ItblBOC_DesignationRepository objtblBOC_DesignationRepository, IUnitofWork unitOfWork)
{
 _tblBOC_DesignationRepository = objtblBOC_DesignationRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBOC_DesignationService Members
public IEnumerable<tblBOC_Designation> GettblBOC_Designations()
{
 return _tblBOC_DesignationRepository.GetAll();
}
public IQueryable<tblBOC_Designation> GettblBOC_Designations(Expression<Func<tblBOC_Designation, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBOC_DesignationRepository.GetMany(where);
}
public tblBOC_Designation GettblBOC_DesignationById(int id)
{
 return _tblBOC_DesignationRepository.GetById(id);
}
public void InserttblBOC_Designation(tblBOC_Designation objtblBOC_Designation)
{
_tblBOC_DesignationRepository.Add(objtblBOC_Designation);
_unitOfWork.Commit();
}
public void InsertBulktblBOC_Designation(IEnumerable<tblBOC_Designation> objtblBOC_Designation)
{
foreach (var item in objtblBOC_Designation)
{
 _tblBOC_DesignationRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBOC_Designation(tblBOC_Designation objtblBOC_Designation)
{
   _tblBOC_DesignationRepository.Update(objtblBOC_Designation);
   _unitOfWork.Commit();
 }
public void DeletetblBOC_Designation(tblBOC_Designation objtblBOC_Designation)
{
    _tblBOC_DesignationRepository.Delete(objtblBOC_Designation);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBOC_DesignationRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBOC_DesignationRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBOC_DesignationRepository != null)
       {
           _tblBOC_DesignationRepository.Dispose();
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
 ~tblBOC_DesignationService()
 {
     Dispose();
 }
}
}
