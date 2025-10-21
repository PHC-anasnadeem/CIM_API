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
public class Reg_Date_Update_7thJan2022__Service : IReg_Date_Update_7thJan2022__Service
{
private readonly IReg_Date_Update_7thJan2022__Repository _Reg_Date_Update_7thJan2022__Repository;
private readonly IUnitofWork _unitOfWork;
public Reg_Date_Update_7thJan2022__Service(IReg_Date_Update_7thJan2022__Repository objReg_Date_Update_7thJan2022__Repository, IUnitofWork unitOfWork)
{
 _Reg_Date_Update_7thJan2022__Repository = objReg_Date_Update_7thJan2022__Repository;
 _unitOfWork = unitOfWork;
}
#region IReg_Date_Update_7thJan2022__Service Members
public IEnumerable<Reg_Date_Update_7thJan2022__> GetReg_Date_Update_7thJan2022__s()
{
 return _Reg_Date_Update_7thJan2022__Repository.GetAll();
}
public IQueryable<Reg_Date_Update_7thJan2022__> GetReg_Date_Update_7thJan2022__s(Expression<Func<Reg_Date_Update_7thJan2022__, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _Reg_Date_Update_7thJan2022__Repository.GetMany(where);
}
public Reg_Date_Update_7thJan2022__ GetReg_Date_Update_7thJan2022__ById(int id)
{
 return _Reg_Date_Update_7thJan2022__Repository.GetById(id);
}
public void InsertReg_Date_Update_7thJan2022__(Reg_Date_Update_7thJan2022__ objReg_Date_Update_7thJan2022__)
{
_Reg_Date_Update_7thJan2022__Repository.Add(objReg_Date_Update_7thJan2022__);
_unitOfWork.Commit();
}
public void InsertBulkReg_Date_Update_7thJan2022__(IEnumerable<Reg_Date_Update_7thJan2022__> objReg_Date_Update_7thJan2022__)
{
foreach (var item in objReg_Date_Update_7thJan2022__)
{
 _Reg_Date_Update_7thJan2022__Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateReg_Date_Update_7thJan2022__(Reg_Date_Update_7thJan2022__ objReg_Date_Update_7thJan2022__)
{
   _Reg_Date_Update_7thJan2022__Repository.Update(objReg_Date_Update_7thJan2022__);
   _unitOfWork.Commit();
 }
public void DeleteReg_Date_Update_7thJan2022__(Reg_Date_Update_7thJan2022__ objReg_Date_Update_7thJan2022__)
{
    _Reg_Date_Update_7thJan2022__Repository.Delete(objReg_Date_Update_7thJan2022__);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _Reg_Date_Update_7thJan2022__Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _Reg_Date_Update_7thJan2022__Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_Reg_Date_Update_7thJan2022__Repository != null)
       {
           _Reg_Date_Update_7thJan2022__Repository.Dispose();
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
 ~Reg_Date_Update_7thJan2022__Service()
 {
     Dispose();
 }
}
}
