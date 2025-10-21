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
public class tblHCE_ServicesService : ItblHCE_ServicesService
{
private readonly ItblHCE_ServicesRepository _tblHCE_ServicesRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCE_ServicesService(ItblHCE_ServicesRepository objtblHCE_ServicesRepository, IUnitofWork unitOfWork)
{
 _tblHCE_ServicesRepository = objtblHCE_ServicesRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCE_ServicesService Members
public IEnumerable<tblHCE_Services> GettblHCE_Servicess()
{
 return _tblHCE_ServicesRepository.GetAll();
}
public IQueryable<tblHCE_Services> GettblHCE_Servicess(Expression<Func<tblHCE_Services, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCE_ServicesRepository.GetMany(where);
}
public tblHCE_Services GettblHCE_ServicesById(int id)
{
 return _tblHCE_ServicesRepository.GetById(id);
}
public void InserttblHCE_Services(tblHCE_Services objtblHCE_Services)
{
_tblHCE_ServicesRepository.Add(objtblHCE_Services);
_unitOfWork.Commit();
}
public void InsertBulktblHCE_Services(IEnumerable<tblHCE_Services> objtblHCE_Services)
{
foreach (var item in objtblHCE_Services)
{
 _tblHCE_ServicesRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCE_Services(tblHCE_Services objtblHCE_Services)
{
   _tblHCE_ServicesRepository.Update(objtblHCE_Services);
   _unitOfWork.Commit();
 }
public void DeletetblHCE_Services(tblHCE_Services objtblHCE_Services)
{
    _tblHCE_ServicesRepository.Delete(objtblHCE_Services);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCE_ServicesRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCE_ServicesRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCE_ServicesRepository != null)
       {
           _tblHCE_ServicesRepository.Dispose();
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
 ~tblHCE_ServicesService()
 {
     Dispose();
 }
}
}
