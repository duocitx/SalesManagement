CREATE DATABASE [SalesManagement.Globalization];

CREATE TABLE [dbo].[Resources] (
    [Culture] NCHAR(5)      NOT NULL,
    [Name]    NVARCHAR (255) NOT NULL,
    [Value]   NVARCHAR (MAX) NOT NULL,
    PRIMARY KEY CLUSTERED ([Culture] ASC, [Name] ASC)
);
