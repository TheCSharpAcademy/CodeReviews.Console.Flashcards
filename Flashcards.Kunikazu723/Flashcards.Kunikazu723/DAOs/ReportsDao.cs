using Dapper;
using Flashcards.Kunikazu723.DTO;
using Microsoft.Data.SqlClient;

namespace Flashcards.Kunikazu723.DAOs
{
    public class ReportsDao 
    {
        private readonly string _connectionString;

        public ReportsDao(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<MonthlyAggregatorReportDto> GetAmounSessionPerMonthReport(int selectedYear)
        {
            var sql = @"SELECT StackName, 
                        [1] AS Jan, 
                        [2] AS Feb, 
                        [3] AS Mar, 
                        [4] AS Apr, 
                        [5] AS May, 
                        [6] AS Jun, 
                        [7] AS Jul, 
                        [8] AS Aug, 
                        [9] AS Sep, 
                        [10] AS Oct, 
                        [11] AS Nov, 
                        [12] AS [Dec]
                        FROM (
	                        SELECT 
		                        Stacks.Name AS StackName,
		                        Stacks.Name AS SessionToCount,
		                        MONTH(StudySessions.CreatedAt) AS MonthNum
	                        FROM StudySessions
	                        JOIN Stacks 
		                        ON Stacks.Id = StudySessions.StackId
                            WHERE YEAR(StudySessions.CreatedAt) = @Year
                        ) AS SourceData
                        PIVOT (
	                        COUNT(SessionToCount)
	                        FOR MonthNum IN ([1], [2], [3], [4], [5], [6], [7], [8], [9], [10], [11], [12])
                        ) AS PivotTable";
            using var connection = new SqlConnection(_connectionString);
            return connection.Query<MonthlyAggregatorReportDto>(sql, new {Year = selectedYear}).ToList();
        }
        public List<MonthlyAggregatorReportDto> GetAvgScorePerMonthPerStackReport(int selectedYear)
        {
            var sql = @"SELECT StackName, 
                        CAST(ISNULL([1], 0) AS DECIMAL(5,2)) AS Jan, 
                        CAST(ISNULL([2], 0) AS DECIMAL(5,2)) AS Feb, 
                        CAST(ISNULL([3], 0) AS DECIMAL(5,2)) AS Mar, 
                        CAST(ISNULL([4], 0) AS DECIMAL(5,2)) AS Apr, 
                        CAST(ISNULL([5], 0) AS DECIMAL(5,2)) AS May, 
                        CAST(ISNULL([6], 0) AS DECIMAL(5,2)) AS Jun, 
                        CAST(ISNULL([7], 0) AS DECIMAL(5,2)) AS Jul, 
                        CAST(ISNULL([8], 0) AS DECIMAL(5,2)) AS Aug, 
                        CAST(ISNULL([9], 0) AS DECIMAL(5,2)) AS Sep, 
                        CAST(ISNULL([10], 0) AS DECIMAL(5,2)) AS Oct, 
                        CAST(ISNULL([11], 0) AS DECIMAL(5,2)) AS Nov, 
                        CAST(ISNULL([12], 0) AS DECIMAL(5,2)) AS [Dec]
                        FROM (
	                        SELECT 
		                        Stacks.Name AS StackName,
		                        Score AS ScoreToAvg,
		                        MONTH(StudySessions.CreatedAt) AS MonthNum
	                        FROM StudySessions
	                        JOIN Stacks 
		                        ON Stacks.Id = StudySessions.StackId
                            WHERE YEAR(StudySessions.CreatedAt) = @Year
                        ) AS SourceData
                        PIVOT (
	                        AVG(ScoreToAvg)
	                        FOR MonthNum IN ([1], [2], [3], [4], [5], [6], [7], [8], [9], [10], [11], [12])
                        ) AS PivotTable";
            using var connection = new SqlConnection(_connectionString);
            return connection.Query<MonthlyAggregatorReportDto>(sql, new {Year = selectedYear}).ToList();
        }

        public List<int> GetAvailableSessionYears()
        {
            var sql = @"SELECT DISTINCT YEAR(CreatedAt) AS [Year] FROM StudySessions;";
            using var connection = new SqlConnection(_connectionString);
            return connection.Query<int>(sql).ToList();
        }
    }
}
