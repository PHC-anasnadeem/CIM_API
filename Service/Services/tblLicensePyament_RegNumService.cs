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
public class tblLicensePyament_RegNumService : ItblLicensePyament_RegNumService
{
private readonly ItblLicensePyament_RegNumRepository _tblLicensePyament_RegNumRepository;
private readonly IUnitofWork _unitOfWork;
public tblLicensePyament_RegNumService(ItblLicensePyament_RegNumRepository objtblLicensePyament_RegNumRepository, IUnitofWork unitOfWork)
{
 _tblLicensePyament_RegNumRepository = objtblLicensePyament_RegNumRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLicensePyament_RegNumService Members
public IEnumerable<tblLicensePyament_RegNum> GettblLicensePyament_RegNums()
{
 return _tblLicensePyament_RegNumRepository.GetAll();
}
public IQueryable<tblLicensePyament_RegNum> GettblLicensePyament_RegNums(Expression<Func<tblLicensePyament_RegNum, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLicensePyament_RegNumRepository.GetMany(where);
}
public tblLicensePyament_RegNum GettblLicensePyament_RegNumById(int id)
{
 return _tblLicensePyament_RegNumRepository.GetById(id);
}
public void InserttblLicensePyament_RegNum(tblLicensePyament_RegNum objtblLicensePyament_RegNum)
{
_tblLicensePyament_RegNumRepository.Add(objtblLicensePyament_RegNum);
_unitOfWork.Commit();
}
public void InsertBulktblLicensePyament_RegNum(IEnumerable<tblLicensePyament_RegNum> objtblLicensePyament_RegNum)
{
foreach (var item in objtblLicensePyament_RegNum)
{
 _tblLicensePyament_RegNumRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLicensePyament_RegNum(tblLicensePyament_RegNum objtblLicensePyament_RegNum)
{
   _tblLicensePyament_RegNumRepository.Update(objtblLicensePyament_RegNum);
   _unitOfWork.Commit();
 }
public void DeletetblLicensePyament_RegNum(tblLicensePyament_RegNum objtblLicensePyament_RegNum)
{
    _tblLicensePyament_RegNumRepository.Delete(objtblLicensePyament_RegNum);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLicensePyament_RegNumRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLicensePyament_RegNumRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLicensePyament_RegNumRepository != null)
       {
           _tblLicensePyament_RegNumRepository.Dispose();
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
 ~tblLicensePyament_RegNumService()
 {
     Dispose();
 }
}
}
