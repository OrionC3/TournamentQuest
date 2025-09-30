CREATE TABLE [dbo].[Tournament_Category]
(
	[Tournament_Id] INT NOT NULL FOREIGN KEY REFERENCES Tournament(Id),
	[Category_Id] INT NOT NULL FOREIGN KEY REFERENCES Category(Id),
	CONSTRAINT Tournament_Category_PK PRIMARY KEY(Tournament_Id, Category_Id),

)
