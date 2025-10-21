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
public class PL_Cert_Update_7thJan2022_B3Service : IPL_Cert_Update_7thJan2022_B3Service
{
private readonly IPL_Cert_Update_7thJan2022_B3Repository _PL_Cert_Update_7thJan2022_B3Repository;
private readonly IUnitofWork _unitOfWork;
public PL_Cert_Update_7thJan2022_B3Service(IPL_Cert_Update_7thJan2022_B3Repository objPL_Cert_Update_7thJan2022_B3Repository, IUnitofWork unitOfWork)
{
 _PL_Cert_Update_7thJan2022_B3Repository = objPL_Cert_Update_7thJan2022_B3Repository;
 _unitOfWork = unitOfWork;
}
#region IPL_Cert_Update_7thJan2022_B3Service Members
public IEnumerable<PL_Cert_Update_7thJan2022_B3> GetPL_Cert_Update_7thJan2022_B3s()
{
 return _PL_Cert_Update_7thJan2022_B3Repository.GetAll();
}
public IQueryable<PL_Cert_Update_7thJan2022_B3> GetPL_Cert_Update_7thJan2022_B3s(Expression<Func<PL_Cert_Update_7thJan2022_B3, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _PL_Cert_Update_7thJan2022_B3Repository.GetMany(where);
}
public PL_Cert_Update_7thJan2022_B3 GetPL_Cert_Update_7thJan2022_B3ById(int id)
{
 return _PL_Cert_Update_7thJan2022_B3Repository.GetById(id);
}
public void InsertPL_Cert_Update_7thJan2022_B3(PL_Cert_Update_7thJan2022_B3 objPL_Cert_Update_7thJan2022_B3)
{
_PL_Cert_Update_7thJan2022_B3Repository.Add(objPL_Cert_Update_7thJan2022_B3);
_unitOfWork.Commit();
}
public void InsertBulkPL_Cert_Update_7thJan2022_B3(IEnumerable<PL_Cert_Update_7thJan2022_B3> objPL_Cert_Update_7thJan2022_B3)
{
foreach (var item in objPL_Cert_Update_7thJan2022_B3)
{
 _PL_Cert_Update_7thJan2022_B3Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatePL_Cert_Update_7thJan2022_B3(PL_Cert_Update_7thJan2022_B3 objPL_Cert_Update_7thJan2022_B3)
{
   _PL_Cert_Update_7thJan2022_B3Repository.Update(objPL_Cert_Update_7thJan2022_B3);
   _unitOfWork.Commit();
 }
public void DeletePL_Cert_Update_7thJan2022_B3(PL_Cert_Update_7thJan2022_B3 objPL_Cert_Update_7thJan2022_B3)
{
    _PL_Cert_Update_7thJan2022_B3Repository.Delete(objPL_Cert_Update_7thJan2022_B3);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _PL_Cert_Update_7thJan2022_B3Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _PL_Cert_Update_7thJan2022_B3Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_PL_Cert_Update_7thJan2022_B3Repository != null)
       {
           _PL_Cert_Update_7thJan2022_B3Repository.Dispose();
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
 ~PL_Cert_Update_7thJan2022_B3Service()
 {
     Dispose();
 }
}
}
