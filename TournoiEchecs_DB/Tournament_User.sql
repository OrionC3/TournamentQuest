CREATE TABLE [dbo].[Tournament_User]
(
	Tournament_Id INT NOT NULL FOREIGN KEY REFERENCES Tournament(Id),
	[User_Id] INT NOT NULL FOREIGN KEY REFERENCES [User_](Id),
	CONSTRAINT Tournament_User_PK PRIMARY KEY(Tournament_Id, [User_Id])
)
