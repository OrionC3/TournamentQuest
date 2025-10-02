CREATE TABLE [dbo].[Tournament_Score]
(
	[Tournament_Id] INT NOT NULL FOREIGN KEY REFERENCES Tournament(Id),
	[User_Id] INT NOT NULL FOREIGN KEY REFERENCES User_(Id),
	[Score] DECIMAL NOT NULL, 
)
