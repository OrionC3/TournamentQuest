CREATE TABLE [dbo].[Tournament]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY,
	[Name] NVARCHAR(100) NOT NULL,
	[Location] NVARCHAR(255),
	[Registered_Nubmer] INT NOT NULL,
	[Min_Players] INT NOT NULL,
	[Max_Players] INT NOT NULL,
	[Min_Elo] INT,
	[Max_Elo] INT,
	[Status_Id] INT NOT NULL FOREIGN KEY REFERENCES [Status](Id),
	[current_Round] INT NOT NULL, 
	[Women_Only] BIT NOT NULL,
	[Inscription_End_Date] DATETIME2 NOT NULL,
	[Created_Date] DATETIME2 NOT NULL,
	[Update_Date] DATETIME2 NOT NULL,


)
