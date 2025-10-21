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
public class tblRequestForReg_DeReg_From_PHC_ProdService : ItblRequestForReg_DeReg_From_PHC_ProdService
{
private readonly ItblRequestForReg_DeReg_From_PHC_ProdRepository _tblRequestForReg_DeReg_From_PHC_ProdRepository;
private readonly IUnitofWork _unitOfWork;
public tblRequestForReg_DeReg_From_PHC_ProdService(ItblRequestForReg_DeReg_From_PHC_ProdRepository objtblRequestForReg_DeReg_From_PHC_ProdRepository, IUnitofWork unitOfWork)
{
 _tblRequestForReg_DeReg_From_PHC_ProdRepository = objtblRequestForReg_DeReg_From_PHC_ProdRepository;
 _unitOfWork = unitOfWork;
}
#region ItblRequestForReg_DeReg_From_PHC_ProdService Members
public IEnumerable<tblRequestForReg_DeReg_From_PHC_Prod> GettblRequestForReg_DeReg_From_PHC_Prods()
{
 return _tblRequestForReg_DeReg_From_PHC_ProdRepository.GetAll();
}
public IQueryable<tblRequestForReg_DeReg_From_PHC_Prod> GettblRequestForReg_DeReg_From_PHC_Prods(Expression<Func<tblRequestForReg_DeReg_From_PHC_Prod, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblRequestForReg_DeReg_From_PHC_ProdRepository.GetMany(where);
}
public tblRequestForReg_DeReg_From_PHC_Prod GettblRequestForReg_DeReg_From_PHC_ProdById(int id)
{
 return _tblRequestForReg_DeReg_From_PHC_ProdRepository.GetById(id);
}
public void InserttblRequestForReg_DeReg_From_PHC_Prod(tblRequestForReg_DeReg_From_PHC_Prod objtblRequestForReg_DeReg_From_PHC_Prod)
{
_tblRequestForReg_DeReg_From_PHC_ProdRepository.Add(objtblRequestForReg_DeReg_From_PHC_Prod);
_unitOfWork.Commit();
}
public void InsertBulktblRequestForReg_DeReg_From_PHC_Prod(IEnumerable<tblRequestForReg_DeReg_From_PHC_Prod> objtblRequestForReg_DeReg_From_PHC_Prod)
{
foreach (var item in objtblRequestForReg_DeReg_From_PHC_Prod)
{
 _tblRequestForReg_DeReg_From_PHC_ProdRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblRequestForReg_DeReg_From_PHC_Prod(tblRequestForReg_DeReg_From_PHC_Prod objtblRequestForReg_DeReg_From_PHC_Prod)
{
   _tblRequestForReg_DeReg_From_PHC_ProdRepository.Update(objtblRequestForReg_DeReg_From_PHC_Prod);
   _unitOfWork.Commit();
 }
public void DeletetblRequestForReg_DeReg_From_PHC_Prod(tblRequestForReg_DeReg_From_PHC_Prod objtblRequestForReg_DeReg_From_PHC_Prod)
{
    _tblRequestForReg_DeReg_From_PHC_ProdRepository.Delete(objtblRequestForReg_DeReg_From_PHC_Prod);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblRequestForReg_DeReg_From_PHC_ProdRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblRequestForReg_DeReg_From_PHC_ProdRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblRequestForReg_DeReg_From_PHC_ProdRepository != null)
       {
           _tblRequestForReg_DeReg_From_PHC_ProdRepository.Dispose();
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
 ~tblRequestForReg_DeReg_From_PHC_ProdService()
 {
     Dispose();
 }
}
}
