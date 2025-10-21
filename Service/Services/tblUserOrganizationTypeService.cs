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
public class tblUserOrganizationTypeService : ItblUserOrganizationTypeService
{
private readonly ItblUserOrganizationTypeRepository _tblUserOrganizationTypeRepository;
private readonly IUnitofWork _unitOfWork;
public tblUserOrganizationTypeService(ItblUserOrganizationTypeRepository objtblUserOrganizationTypeRepository, IUnitofWork unitOfWork)
{
 _tblUserOrganizationTypeRepository = objtblUserOrganizationTypeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblUserOrganizationTypeService Members
public IEnumerable<tblUserOrganizationType> GettblUserOrganizationTypes()
{
 return _tblUserOrganizationTypeRepository.GetAll();
}
public IQueryable<tblUserOrganizationType> GettblUserOrganizationTypes(Expression<Func<tblUserOrganizationType, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblUserOrganizationTypeRepository.GetMany(where);
}
public tblUserOrganizationType GettblUserOrganizationTypeById(int id)
{
 return _tblUserOrganizationTypeRepository.GetById(id);
}
public void InserttblUserOrganizationType(tblUserOrganizationType objtblUserOrganizationType)
{
_tblUserOrganizationTypeRepository.Add(objtblUserOrganizationType);
_unitOfWork.Commit();
}
public void InsertBulktblUserOrganizationType(IEnumerable<tblUserOrganizationType> objtblUserOrganizationType)
{
foreach (var item in objtblUserOrganizationType)
{
 _tblUserOrganizationTypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblUserOrganizationType(tblUserOrganizationType objtblUserOrganizationType)
{
   _tblUserOrganizationTypeRepository.Update(objtblUserOrganizationType);
   _unitOfWork.Commit();
 }
public void DeletetblUserOrganizationType(tblUserOrganizationType objtblUserOrganizationType)
{
    _tblUserOrganizationTypeRepository.Delete(objtblUserOrganizationType);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblUserOrganizationTypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblUserOrganizationTypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblUserOrganizationTypeRepository != null)
       {
           _tblUserOrganizationTypeRepository.Dispose();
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
 ~tblUserOrganizationTypeService()
 {
     Dispose();
 }
}
}
