CREATE OR ALTER PROCEDURE [dbo].[ACD_Ticket_SelectAll]
AS
BEGIN
    SELECT 
        [id],
        [title],
        [description],
        [status],
        [priority],
        [created_by],
        [assigned_to],
        [created_at]
    FROM [dbo].[tickets];
END




CREATE OR ALTER PROCEDURE [dbo].[ACD_Ticket_SelectByID]
    @TicketID INT
AS
BEGIN
    SELECT 
        id AS TicketID,
        title,
        description,
        status,
        priority,
        created_by,
        assigned_to,
        created_at
    FROM tickets
    WHERE id = @TicketID;
END


CREATE OR ALTER PROCEDURE [dbo].[ACD_Ticket_Insert]
    @Title VARCHAR(255),
    @Description TEXT,
    @Priority VARCHAR(20),
    @CreatedBy INT
AS
BEGIN
    INSERT INTO [dbo].[tickets] (
        [title],
        [description],
        [priority],
        [created_by],
        [status],
        [created_at]
    )
    VALUES (
        @Title,
        @Description,
        @Priority,
        @CreatedBy,
        'OPEN',
        GETDATE()
    );
END



CREATE OR ALTER PROCEDURE [dbo].[ACD_Ticket_Assign]
    @TicketID INT,
    @AssignedTo INT
AS
BEGIN
    UPDATE [dbo].[tickets]
    SET 
        [assigned_to] = @AssignedTo
    WHERE [id] = @TicketID;
END



CREATE OR ALTER PROCEDURE [dbo].[ACD_Ticket_UpdateStatus]
    @TicketID INT,
    @Status VARCHAR(20)
AS
BEGIN
    UPDATE [dbo].[tickets]
    SET 
        [status] = @Status
    WHERE [id] = @TicketID;
END


CREATE OR ALTER PROCEDURE [dbo].[ACD_Ticket_Delete]
    @TicketID INT
AS
BEGIN
    DELETE FROM [dbo].[tickets]
    WHERE [id] = @TicketID;
END

EXEC ACD_User_SelectByID 2;