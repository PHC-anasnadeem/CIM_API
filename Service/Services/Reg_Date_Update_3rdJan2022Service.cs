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
public class Reg_Date_Update_3rdJan2022Service : IReg_Date_Update_3rdJan2022Service
{
private readonly IReg_Date_Update_3rdJan2022Repository _Reg_Date_Update_3rdJan2022Repository;
private readonly IUnitofWork _unitOfWork;
public Reg_Date_Update_3rdJan2022Service(IReg_Date_Update_3rdJan2022Repository objReg_Date_Update_3rdJan2022Repository, IUnitofWork unitOfWork)
{
 _Reg_Date_Update_3rdJan2022Repository = objReg_Date_Update_3rdJan2022Repository;
 _unitOfWork = unitOfWork;
}
#region IReg_Date_Update_3rdJan2022Service Members
public IEnumerable<Reg_Date_Update_3rdJan2022> GetReg_Date_Update_3rdJan2022s()
{
 return _Reg_Date_Update_3rdJan2022Repository.GetAll();
}
public IQueryable<Reg_Date_Update_3rdJan2022> GetReg_Date_Update_3rdJan2022s(Expression<Func<Reg_Date_Update_3rdJan2022, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _Reg_Date_Update_3rdJan2022Repository.GetMany(where);
}
public Reg_Date_Update_3rdJan2022 GetReg_Date_Update_3rdJan2022ById(int id)
{
 return _Reg_Date_Update_3rdJan2022Repository.GetById(id);
}
public void InsertReg_Date_Update_3rdJan2022(Reg_Date_Update_3rdJan2022 objReg_Date_Update_3rdJan2022)
{
_Reg_Date_Update_3rdJan2022Repository.Add(objReg_Date_Update_3rdJan2022);
_unitOfWork.Commit();
}
public void InsertBulkReg_Date_Update_3rdJan2022(IEnumerable<Reg_Date_Update_3rdJan2022> objReg_Date_Update_3rdJan2022)
{
foreach (var item in objReg_Date_Update_3rdJan2022)
{
 _Reg_Date_Update_3rdJan2022Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateReg_Date_Update_3rdJan2022(Reg_Date_Update_3rdJan2022 objReg_Date_Update_3rdJan2022)
{
   _Reg_Date_Update_3rdJan2022Repository.Update(objReg_Date_Update_3rdJan2022);
   _unitOfWork.Commit();
 }
public void DeleteReg_Date_Update_3rdJan2022(Reg_Date_Update_3rdJan2022 objReg_Date_Update_3rdJan2022)
{
    _Reg_Date_Update_3rdJan2022Repository.Delete(objReg_Date_Update_3rdJan2022);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _Reg_Date_Update_3rdJan2022Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _Reg_Date_Update_3rdJan2022Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_Reg_Date_Update_3rdJan2022Repository != null)
       {
           _Reg_Date_Update_3rdJan2022Repository.Dispose();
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
 ~Reg_Date_Update_3rdJan2022Service()
 {
     Dispose();
 }
}
}
