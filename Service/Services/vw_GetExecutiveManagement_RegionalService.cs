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
public class vw_GetExecutiveManagement_RegionalService : Ivw_GetExecutiveManagement_RegionalService
{
private readonly Ivw_GetExecutiveManagement_RegionalRepository _vw_GetExecutiveManagement_RegionalRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetExecutiveManagement_RegionalService(Ivw_GetExecutiveManagement_RegionalRepository objvw_GetExecutiveManagement_RegionalRepository, IUnitofWork unitOfWork)
{
 _vw_GetExecutiveManagement_RegionalRepository = objvw_GetExecutiveManagement_RegionalRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetExecutiveManagement_RegionalService Members
public IEnumerable<vw_GetExecutiveManagement_Regional> Getvw_GetExecutiveManagement_Regionals()
{
 return _vw_GetExecutiveManagement_RegionalRepository.GetAll();
}
public IQueryable<vw_GetExecutiveManagement_Regional> Getvw_GetExecutiveManagement_Regionals(Expression<Func<vw_GetExecutiveManagement_Regional, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetExecutiveManagement_RegionalRepository.GetMany(where);
}
public vw_GetExecutiveManagement_Regional Getvw_GetExecutiveManagement_RegionalById(int id)
{
 return _vw_GetExecutiveManagement_RegionalRepository.GetById(id);
}
public void Insertvw_GetExecutiveManagement_Regional(vw_GetExecutiveManagement_Regional objvw_GetExecutiveManagement_Regional)
{
_vw_GetExecutiveManagement_RegionalRepository.Add(objvw_GetExecutiveManagement_Regional);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetExecutiveManagement_Regional(IEnumerable<vw_GetExecutiveManagement_Regional> objvw_GetExecutiveManagement_Regional)
{
foreach (var item in objvw_GetExecutiveManagement_Regional)
{
 _vw_GetExecutiveManagement_RegionalRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetExecutiveManagement_Regional(vw_GetExecutiveManagement_Regional objvw_GetExecutiveManagement_Regional)
{
   _vw_GetExecutiveManagement_RegionalRepository.Update(objvw_GetExecutiveManagement_Regional);
   _unitOfWork.Commit();
 }
public void Deletevw_GetExecutiveManagement_Regional(vw_GetExecutiveManagement_Regional objvw_GetExecutiveManagement_Regional)
{
    _vw_GetExecutiveManagement_RegionalRepository.Delete(objvw_GetExecutiveManagement_Regional);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetExecutiveManagement_RegionalRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetExecutiveManagement_RegionalRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetExecutiveManagement_RegionalRepository != null)
       {
           _vw_GetExecutiveManagement_RegionalRepository.Dispose();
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
 ~vw_GetExecutiveManagement_RegionalService()
 {
     Dispose();
 }
}
}
