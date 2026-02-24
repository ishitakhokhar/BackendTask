CREATE OR ALTER PROCEDURE [dbo].[ACD_TicketStatusLog_Insert]
    @TicketID INT,
    @OldStatus NVARCHAR(20),
    @NewStatus NVARCHAR(20),
    @ChangedBy INT
AS
    INSERT INTO [dbo].[ACD_TicketStatusLog] (
        [dbo].[ACD_TicketStatusLog].[TicketID],
        [dbo].[ACD_TicketStatusLog].[OldStatus],
        [dbo].[ACD_TicketStatusLog].[NewStatus],
        [dbo].[ACD_TicketStatusLog].[ChangedBy],
        [dbo].[ACD_TicketStatusLog].[ChangedAt]
    )
    VALUES (
        @TicketID,
        @OldStatus,
        @NewStatus,
        @ChangedBy,
        GETDATE()
    );