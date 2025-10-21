using System;
using System.Collections.Generic;
using DataAccess.BLL;
using System.Collections;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
namespace Service.Contracts
{
public interface ItblReg_MedicalStaffService : IDisposable
{
 IEnumerable<tblReg_MedicalStaff> GettblReg_MedicalStaffs();
IQueryable<tblReg_MedicalStaff> GettblReg_MedicalStaffs(Expression<Func<tblReg_MedicalStaff, bool>> where);
tblReg_MedicalStaff GettblReg_MedicalStaffById(int id);
void InserttblReg_MedicalStaff(tblReg_MedicalStaff objtblReg_MedicalStaff);
void InsertBulktblReg_MedicalStaff(IEnumerable<tblReg_MedicalStaff> objtblReg_MedicalStaff);
void UpdatetblReg_MedicalStaff(tblReg_MedicalStaff objtblReg_MedicalStaff);
void DeletetblReg_MedicalStaff(tblReg_MedicalStaff objtblReg_MedicalStaff);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
