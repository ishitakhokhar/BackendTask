CREATE DATABASE Support_Ticket_Management;

CREATE TABLE roles
(
	id INT IDENTITY(1,1) PRIMARY KEY,
	name VARCHAR(20) NOT NULL UNIQUE
)

INSERT INTO roles(name)
VALUES ('MANAGER'),('SUPPORT'),('USER')

CREATE TABLE users 
(
    id INT IDENTITY(1,1) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    email VARCHAR(255) NOT NULL UNIQUE,
    [password] VARCHAR(255) NOT NULL,
    created_at DATETIME DEFAULT GETDATE(),
    role_id INT NOT NULL FOREIGN KEY REFERENCES roles(id),
);

CREATE TABLE tickets
(
      id INT IDENTITY(1,1) PRIMARY KEY,
      title VARCHAR(255) NOT NULL,
      description TEXT NOT NULL,
      status VARCHAR(20) NOT NULL DEFAULT 'OPEN',
      priority VARCHAR(20) NOT NULL DEFAULT 'MEDIUM', 
      created_by INT NOT NULL FOREIGN KEY REFERENCES users(id),
      assigned_to INT NULL FOREIGN KEY REFERENCES users(id),
      created_at DATETIME DEFAULT GETDATE(),
       CONSTRAINT CHK_ticket_satus CHECK(status IN ('OPEN','IN_PROGRESS','RESOLVED','CLOSED')),
      CONSTRAINT CHK_ticket_priority CHECK (priority IN ('LOW','MEDIUM','HIGH'))
);

CREATE TABLE ticket_comments
(
    id INT IDENTITY(1,1) PRIMARY KEY,
    ticket_id INT NOT NULL FOREIGN KEY REFERENCES tickets ON DELETE CASCADE,
    user_id INT NOT NULL FOREIGN KEY REFERENCES users(id),
    comment TEXT NULL,
    created_at DATETIME DEFAULT GETDATE(),
);

CREATE TABLE ticket_status_log
(
    id INT IDENTITY(1,1) PRIMARY KEY,
    ticket_id INT NOT NULL FOREIGN KEY REFERENCES tickets ON DELETE CASCADE,
    old_status VARCHAR(20) NOT NULL,
    new_status VARCHAR(20) NOT NULL,
    changes_by INT NOT NULL FOREIGN KEY REFERENCES users(id), 
    changed_at DATETIME DEFAULT GETDATE(),
    CONSTRAINT CHK_old_status CHECK (old_status IN ('OPEN','IN_PROGRESS','RESOLVED','CLOSED')),
    CONSTRAINT CHK_new_status CHECK (new_status IN ('OPEN','IN_PROGRESS','RESOLVED','CLOSED'))
)


INSERT INTO users (name, Email, Password, role_id)
VALUES (
    'Admin',
    'admin@gmail.com',
    '$2a$12$AmlPhHnQuy3mCqVz92zvSeiFqKYpCfuxT1U2sedawUMXExNqFo2ga',
    1
);

SELECT * FROM users WHERE Email = 'admin@gmail.com';

delete from users where id=1

select * from tickets

SELECT * FROM ticket_comments;

EXEC ACD_TicketComment_SelectByID @CommentID = 8;