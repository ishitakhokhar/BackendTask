CREATE OR ALTER PROCEDURE [dbo].[ACD_TicketComment_SelectByTicketID]
    @TicketID INT
AS
BEGIN
    SELECT 
        id AS CommentID,
        ticket_id AS TicketID,
        user_id AS UserID,
        comment AS Comment,
        created_at AS Created
    FROM ticket_comments
    WHERE ticket_id = @TicketID;
END

CREATE OR ALTER PROCEDURE [dbo].[ACD_TicketComment_Insert]
    @TicketID INT,
    @UserID INT,
    @Comment NVARCHAR(MAX)
AS
BEGIN
    INSERT INTO ticket_comments
    (
        ticket_id,
        user_id,
        comment,
        created_at
    )
    VALUES
    (
        @TicketID,
        @UserID,
        @Comment,
        GETDATE()
    );
END

CREATE OR ALTER PROCEDURE [dbo].[ACD_TicketComment_Delete]
    @CommentID INT
AS
BEGIN
    DELETE FROM ticket_comments
    WHERE id = @CommentID;
END

CREATE OR ALTER PROCEDURE [dbo].[ACD_TicketComment_SelectByID]
    @CommentID INT
AS
BEGIN
    SELECT 
        id AS CommentID,
        ticket_id AS TicketID,
        user_id AS UserID,
        comment AS Comment,
        created_at AS Created
    FROM ticket_comments
    WHERE id = @CommentID;
END

CREATE OR ALTER PROCEDURE [dbo].[ACD_TicketComment_Update]
    @CommentID INT,
    @Comment NVARCHAR(MAX)
AS
BEGIN
    UPDATE [dbo].[ticket_comments]
    SET 
        [dbo].[ticket_comments].[Comment] = @Comment
    WHERE [dbo].[ticket_comments].[id] = @CommentID;
END

    CREATE OR ALTER PROCEDURE [dbo].[ACD_TicketComment_SelectByID]
    @CommentID INT
AS
BEGIN
    SELECT 
        id AS CommentID,
        ticket_id AS TicketID,
        user_id AS UserID,
        comment AS Comment,
        created_at AS Created
    FROM ticket_comments
    WHERE id = @CommentID;
END


    CREATE OR ALTER PROCEDURE ACD_TicketComment_Delete
    @CommentID INT
AS
BEGIN
    DELETE FROM ticket_comments
    WHERE id = @CommentID;
END

    EXEC ACD_TicketComment_Insert
    @TicketID = 1,
    @UserID = 2,
    @Comment = 'SQL direct test';

    SELECT * FROM ticket_comments;
