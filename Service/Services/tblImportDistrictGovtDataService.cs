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
public class tblImportDistrictGovtDataService : ItblImportDistrictGovtDataService
{
private readonly ItblImportDistrictGovtDataRepository _tblImportDistrictGovtDataRepository;
private readonly IUnitofWork _unitOfWork;
public tblImportDistrictGovtDataService(ItblImportDistrictGovtDataRepository objtblImportDistrictGovtDataRepository, IUnitofWork unitOfWork)
{
 _tblImportDistrictGovtDataRepository = objtblImportDistrictGovtDataRepository;
 _unitOfWork = unitOfWork;
}
#region ItblImportDistrictGovtDataService Members
public IEnumerable<tblImportDistrictGovtData> GettblImportDistrictGovtDatas()
{
 return _tblImportDistrictGovtDataRepository.GetAll();
}
public IQueryable<tblImportDistrictGovtData> GettblImportDistrictGovtDatas(Expression<Func<tblImportDistrictGovtData, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblImportDistrictGovtDataRepository.GetMany(where);
}
public tblImportDistrictGovtData GettblImportDistrictGovtDataById(int id)
{
 return _tblImportDistrictGovtDataRepository.GetById(id);
}
public void InserttblImportDistrictGovtData(tblImportDistrictGovtData objtblImportDistrictGovtData)
{
_tblImportDistrictGovtDataRepository.Add(objtblImportDistrictGovtData);
_unitOfWork.Commit();
}
public void InsertBulktblImportDistrictGovtData(IEnumerable<tblImportDistrictGovtData> objtblImportDistrictGovtData)
{
foreach (var item in objtblImportDistrictGovtData)
{
 _tblImportDistrictGovtDataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblImportDistrictGovtData(tblImportDistrictGovtData objtblImportDistrictGovtData)
{
   _tblImportDistrictGovtDataRepository.Update(objtblImportDistrictGovtData);
   _unitOfWork.Commit();
 }
public void DeletetblImportDistrictGovtData(tblImportDistrictGovtData objtblImportDistrictGovtData)
{
    _tblImportDistrictGovtDataRepository.Delete(objtblImportDistrictGovtData);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblImportDistrictGovtDataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblImportDistrictGovtDataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblImportDistrictGovtDataRepository != null)
       {
           _tblImportDistrictGovtDataRepository.Dispose();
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
 ~tblImportDistrictGovtDataService()
 {
     Dispose();
 }
}
}
