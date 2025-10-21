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
public class tblStatus_LicensingService : ItblStatus_LicensingService
{
private readonly ItblStatus_LicensingRepository _tblStatus_LicensingRepository;
private readonly IUnitofWork _unitOfWork;
public tblStatus_LicensingService(ItblStatus_LicensingRepository objtblStatus_LicensingRepository, IUnitofWork unitOfWork)
{
 _tblStatus_LicensingRepository = objtblStatus_LicensingRepository;
 _unitOfWork = unitOfWork;
}
#region ItblStatus_LicensingService Members
public IEnumerable<tblStatus_Licensing> GettblStatus_Licensings()
{
 return _tblStatus_LicensingRepository.GetAll();
}
public IQueryable<tblStatus_Licensing> GettblStatus_Licensings(Expression<Func<tblStatus_Licensing, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblStatus_LicensingRepository.GetMany(where);
}
public tblStatus_Licensing GettblStatus_LicensingById(int id)
{
 return _tblStatus_LicensingRepository.GetById(id);
}
public void InserttblStatus_Licensing(tblStatus_Licensing objtblStatus_Licensing)
{
_tblStatus_LicensingRepository.Add(objtblStatus_Licensing);
_unitOfWork.Commit();
}
public void InsertBulktblStatus_Licensing(IEnumerable<tblStatus_Licensing> objtblStatus_Licensing)
{
foreach (var item in objtblStatus_Licensing)
{
 _tblStatus_LicensingRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblStatus_Licensing(tblStatus_Licensing objtblStatus_Licensing)
{
   _tblStatus_LicensingRepository.Update(objtblStatus_Licensing);
   _unitOfWork.Commit();
 }
public void DeletetblStatus_Licensing(tblStatus_Licensing objtblStatus_Licensing)
{
    _tblStatus_LicensingRepository.Delete(objtblStatus_Licensing);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblStatus_LicensingRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblStatus_LicensingRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblStatus_LicensingRepository != null)
       {
           _tblStatus_LicensingRepository.Dispose();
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
 ~tblStatus_LicensingService()
 {
     Dispose();
 }
}
}
