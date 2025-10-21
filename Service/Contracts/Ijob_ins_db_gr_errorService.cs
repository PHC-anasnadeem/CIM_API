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
public interface Ijob_ins_db_gr_errorService : IDisposable
{
 IEnumerable<job_ins_db_gr_error> Getjob_ins_db_gr_errors();
IQueryable<job_ins_db_gr_error> Getjob_ins_db_gr_errors(Expression<Func<job_ins_db_gr_error, bool>> where);
job_ins_db_gr_error Getjob_ins_db_gr_errorById(int id);
void Insertjob_ins_db_gr_error(job_ins_db_gr_error objjob_ins_db_gr_error);
void InsertBulkjob_ins_db_gr_error(IEnumerable<job_ins_db_gr_error> objjob_ins_db_gr_error);
void Updatejob_ins_db_gr_error(job_ins_db_gr_error objjob_ins_db_gr_error);
void Deletejob_ins_db_gr_error(job_ins_db_gr_error objjob_ins_db_gr_error);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
