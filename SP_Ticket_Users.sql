CREATE OR ALTER PROCEDURE [dbo].[ACD_User_SelectAll]
AS
BEGIN
    SELECT 
        u.id AS UserID,
        u.name AS UserName,
        u.email AS Email,
        u.password AS Password,
        u.role_id AS RoleID,
        u.created_at AS Created
    FROM [dbo].[users] u;
END


CREATE OR ALTER PROCEDURE [dbo].[ACD_User_SelectByID]
    @UserID INT
AS
BEGIN
    SELECT 
        u.id AS UserID,
        u.name AS UserName,
        u.email AS Email,
        u.password AS Password,
        u.role_id AS RoleID,
        r.name AS RoleName,
        u.created_at AS Created
    FROM [dbo].[users] u
    INNER JOIN [dbo].[roles] r
        ON u.role_id = r.id
    WHERE u.id = @UserID;
END


CREATE OR ALTER PROCEDURE [dbo].[ACD_User_Insert]
    @UserName NVARCHAR(100),
    @Email NVARCHAR(100),
    @Password NVARCHAR(200),
    @RoleID INT
AS
BEGIN
    INSERT INTO [dbo].[users]
    (
        name,
        email,
        password,
        role_id,
        created_at
    )
    VALUES
    (
        @UserName,
        @Email,
        @Password,
        @RoleID,
        GETDATE()
    );
END

CREATE OR ALTER PROCEDURE [dbo].[ACD_User_Update]
    @UserID INT,
    @UserName NVARCHAR(100),
    @Email NVARCHAR(100),
    @Password NVARCHAR(200),
    @RoleID INT
AS
    UPDATE [dbo].[ACD_User]
    SET 
        [dbo].[ACD_User].[UserName] = @UserName,
        [dbo].[ACD_User].[Email] = @Email,
        [dbo].[ACD_User].[Password] = @Password,
        [dbo].[ACD_User].[RoleID] = @RoleID
    WHERE [dbo].[ACD_User].[UserID] = @UserID;


CREATE OR ALTER PROCEDURE [dbo].[ACD_User_Delete]
    @UserID INT
AS
    DELETE FROM [dbo].[ACD_User]
    WHERE [dbo].[users].[UserID] = @UserID;

CREATE OR ALTER PROCEDURE [dbo].[ACD_User_Login]
    @Email NVARCHAR(100)
AS
BEGIN
    SELECT 
        u.id AS UserID,
        u.name AS UserName,
        u.email AS Email,
        u.password AS Password,
        r.name AS RoleName
    FROM users u
    INNER JOIN roles r 
        ON u.role_id = r.id
    WHERE u.email = @Email;
END

EXEC ACD_User_Insert
    @UserName = 'TestUser',
    @Email = 'test123@gmail.com',
    @Password = '123',
    @RoleID = 2;
