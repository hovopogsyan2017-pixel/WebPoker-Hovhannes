# WebPoker
Open WebPoker.slnx in Visual Studio with .NET 11 and SQL Server. Set WEBPOKER_SQL to the connection string of a test database before starting Visual Studio. An empty database is initialized on startup. Existing databases need the Player schema including decimal(18,2) Balance, bigint Points, int Raiting, Wins and AccountStatus. EnsureCreated does not upgrade old tables.

Run WebPoker with the HTTPS profile. Sign in from two browser profiles, Join Table, Take a seat and Ready to deal. The bot also plays for account chips. Blinds are 10/20. Whole chips only, up to 100 million on entry. A player needs 20 to start. A three-minute absence counts as leaving when the next request arrives.

Check with two new accounts at 1500 each. If the first small blind folds, expect 1490 and 1510 in the profiles and SQL after restarting. Run SELECT Id, Nickname, Balance FROM dbo.Players to verify. An unfinished hand is lost on restart. Use one server process only.

Run dotnet run --project Checks/Checks.csproj for the in-memory checks.
