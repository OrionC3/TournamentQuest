CREATE TABLE [dbo].[Tournament]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY,
	[Name] NVARCHAR(100) NOT NULL,
	[Location] NVARCHAR(255)NOT NULL,
	[Registered_Number] INT NOT NULL,
	[Min_Players] INT NOT NULL,
	[Max_Players] INT NOT NULL,
	[Min_Elo] INT,
	[Max_Elo] INT,
	[Status] NVARCHAR(50) NOT NULL ,
	[current_Round] INT NOT NULL, 
	[Women_Only] BIT NOT NULL,
	[Registration_End_Date] DATETIME2 NOT NULL,
	[Created_Date] DATETIME2 NOT NULL,
	[Update_Date] DATETIME2 NOT NULL,


)
