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
public class Reg_Cert_Update_7thJan2022_Service : IReg_Cert_Update_7thJan2022_Service
{
private readonly IReg_Cert_Update_7thJan2022_Repository _Reg_Cert_Update_7thJan2022_Repository;
private readonly IUnitofWork _unitOfWork;
public Reg_Cert_Update_7thJan2022_Service(IReg_Cert_Update_7thJan2022_Repository objReg_Cert_Update_7thJan2022_Repository, IUnitofWork unitOfWork)
{
 _Reg_Cert_Update_7thJan2022_Repository = objReg_Cert_Update_7thJan2022_Repository;
 _unitOfWork = unitOfWork;
}
#region IReg_Cert_Update_7thJan2022_Service Members
public IEnumerable<Reg_Cert_Update_7thJan2022_> GetReg_Cert_Update_7thJan2022_s()
{
 return _Reg_Cert_Update_7thJan2022_Repository.GetAll();
}
public IQueryable<Reg_Cert_Update_7thJan2022_> GetReg_Cert_Update_7thJan2022_s(Expression<Func<Reg_Cert_Update_7thJan2022_, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _Reg_Cert_Update_7thJan2022_Repository.GetMany(where);
}
public Reg_Cert_Update_7thJan2022_ GetReg_Cert_Update_7thJan2022_ById(int id)
{
 return _Reg_Cert_Update_7thJan2022_Repository.GetById(id);
}
public void InsertReg_Cert_Update_7thJan2022_(Reg_Cert_Update_7thJan2022_ objReg_Cert_Update_7thJan2022_)
{
_Reg_Cert_Update_7thJan2022_Repository.Add(objReg_Cert_Update_7thJan2022_);
_unitOfWork.Commit();
}
public void InsertBulkReg_Cert_Update_7thJan2022_(IEnumerable<Reg_Cert_Update_7thJan2022_> objReg_Cert_Update_7thJan2022_)
{
foreach (var item in objReg_Cert_Update_7thJan2022_)
{
 _Reg_Cert_Update_7thJan2022_Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateReg_Cert_Update_7thJan2022_(Reg_Cert_Update_7thJan2022_ objReg_Cert_Update_7thJan2022_)
{
   _Reg_Cert_Update_7thJan2022_Repository.Update(objReg_Cert_Update_7thJan2022_);
   _unitOfWork.Commit();
 }
public void DeleteReg_Cert_Update_7thJan2022_(Reg_Cert_Update_7thJan2022_ objReg_Cert_Update_7thJan2022_)
{
    _Reg_Cert_Update_7thJan2022_Repository.Delete(objReg_Cert_Update_7thJan2022_);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _Reg_Cert_Update_7thJan2022_Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _Reg_Cert_Update_7thJan2022_Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_Reg_Cert_Update_7thJan2022_Repository != null)
       {
           _Reg_Cert_Update_7thJan2022_Repository.Dispose();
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
 ~Reg_Cert_Update_7thJan2022_Service()
 {
     Dispose();
 }
}
}
