using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;

namespace Flashcards.Kunikazu723
{
    internal class TableBuilder
    {
        private readonly string _connectionString;

        public TableBuilder(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void CreateTables()
        {
            CreateDatabase();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var transaction = conn.BeginTransaction();

            var sql = """
                IF OBJECT_ID(N'dbo.Stacks') IS NULL
                BEGIN
                	CREATE TABLE dbo.Stacks (
                	    Id INT IDENTITY(1,1) CONSTRAINT PK_Stacks PRIMARY KEY,
                	    Name NVARCHAR(100) NOT NULL CONSTRAINT UQ_Stacks_Name UNIQUE,
                	    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
                    );
                END
                """;
            conn.Execute(sql, transaction: transaction);
            sql = """
                IF OBJECT_ID(N'dbo.Flashcards') IS NULL
                BEGIN
                	CREATE TABLE dbo.Flashcards (
                		Id INT IDENTITY(1,1) CONSTRAINT PK_Flashcards PRIMARY KEY,
                		StackId INT NOT NULL,
                		Front NVARCHAR(200) NOT NULL,
                		Back NVARCHAR(500) NOT NULL,
                		CONSTRAINT FK_Flashcards_Stacks
                			FOREIGN KEY (StackId) REFERENCES Stacks(Id)
                			ON DELETE CASCADE
                	);
                END
                """;
            conn.Execute(sql, transaction: transaction);

            sql = """
                IF OBJECT_ID(N'dbo.StudySessions') IS NULL 
                BEGIN
                	CREATE TABLE dbo.StudySessions (
                	    Id INT IDENTITY(1,1) CONSTRAINT PK_StudySessions PRIMARY KEY,
                	    StackId INT NOT NULL,
                	    Score DECIMAL(5,2) NOT NULL,
                	    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                	    CONSTRAINT FK_StudySessions_Stacks
                		    FOREIGN KEY (StackId) REFERENCES Stacks(Id)
                		    ON DELETE CASCADE
                    );
                END
                """;
            conn.Execute(sql, transaction: transaction);

            transaction.Commit();
        }

        public void CreateDatabase()
        {
            var builder = new SqlConnectionStringBuilder(_connectionString);
            var dbName = builder.InitialCatalog;
            builder.InitialCatalog = "master";

            var sql = $"""
                IF DB_ID(N'{dbName}') IS NULL 
                CREATE DATABASE [{dbName}]
            """;
            using var conn = new SqlConnection(builder.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }

    }
}
